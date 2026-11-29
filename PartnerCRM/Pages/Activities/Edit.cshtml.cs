
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Activities
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Activity Activity { get; set; } = null!;

        [BindProperty]
        public List<int> SelectedInternalPersonIds { get; set; } = new();

        [BindProperty]
        public List<int> SelectedContactParticipantIds { get; set; } = new();

        public SelectList CompaniesList { get; set; } = null!;
        public SelectList ContactsList { get; set; } = null!;
        public SelectList MarketingCampaignsList { get; set; } = null!;

        public List<InternalPerson> InternalPeople { get; set; } = new();
        public List<Contact> PartnerContacts { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var activity = await _context.Activities
                .FirstOrDefaultAsync(a => a.Id == id);

            if (activity == null)
                return NotFound();

            Activity = activity;

            SelectedInternalPersonIds = await _context.ActivityInternalPersons
                .Where(p => p.ActivityId == id)
                .Select(p => p.InternalPersonId)
                .ToListAsync();

            SelectedContactParticipantIds = await _context.ActivityContactParticipants
                .Where(p => p.ActivityId == id)
                .Select(p => p.ContactId)
                .ToListAsync();

            await LoadListsAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var activity = await _context.Activities
                .FirstOrDefaultAsync(a => a.Id == Activity.Id);

            if (activity == null)
                return NotFound();

            // Kontrola aktivní firmy
            var companyExists = await _context.Companies
                .AnyAsync(c =>
                    c.Id == Activity.CompanyId &&
                    c.IsActive &&
                    !c.IsMerged);

            if (!companyExists)
            {
                ModelState.AddModelError(
                    "Activity.CompanyId",
                    "Vyberte platnou aktivní firmu.");
            }

            // Kontrola hlavní kontaktní osoby
            if (Activity.ContactId.HasValue)
            {
                var employmentExists = await _context.ContactEmployments
                    .AnyAsync(e =>
                        e.ContactId == Activity.ContactId.Value &&
                        e.CompanyId == Activity.CompanyId &&
                        e.IsCurrent &&
                        e.Contact.IsActive &&
                        !e.Contact.IsMerged &&
                        e.Company.IsActive &&
                        !e.Company.IsMerged);

                if (!employmentExists)
                {
                    ModelState.AddModelError(
                        "Activity.ContactId",
                        "Kontakt v této firmě aktuálně nepůsobí nebo není aktivní.");
                }
            }

            // Kontrola marketingové kampaně
            if (Activity.MarketingCampaignId.HasValue)
            {
                var campaignExists = await _context.MarketingCampaigns
                    .AnyAsync(c => c.Id == Activity.MarketingCampaignId.Value);

                if (!campaignExists)
                {
                    ModelState.AddModelError(
                        "Activity.MarketingCampaignId",
                        "Vybraná marketingová kampaň neexistuje.");
                }
            }

            // Kontrola interních účastníků GEORGE
            var validInternalIds = await _context.InternalPersons
                .Where(p =>
                    p.IsActive &&
                    SelectedInternalPersonIds.Contains(p.Id))
                .Select(p => p.Id)
                .ToListAsync();

            if (validInternalIds.Count != SelectedInternalPersonIds.Distinct().Count())
            {
                ModelState.AddModelError(
                    "",
                    "Některý z vybraných interních účastníků již není aktivní.");
            }

            // Kontrola účastníků z partnerské firmy
            var validContactIds = await _context.ContactEmployments
                .Where(e =>
                    e.CompanyId == Activity.CompanyId &&
                    e.IsCurrent &&
                    e.Contact.IsActive &&
                    !e.Contact.IsMerged &&
                    e.Company.IsActive &&
                    !e.Company.IsMerged &&
                    SelectedContactParticipantIds.Contains(e.ContactId))
                .Select(e => e.ContactId)
                .Distinct()
                .ToListAsync();

            if (validContactIds.Count != SelectedContactParticipantIds.Distinct().Count())
            {
                ModelState.AddModelError(
                    "",
                    "Některý z vybraných účastníků již v této firmě nepůsobí nebo není aktivní.");
            }

            if (!ModelState.IsValid)
            {
                await LoadListsAsync();
                return Page();
            }

            // Aktualizace základních údajů aktivity
            activity.CompanyId = Activity.CompanyId;
            activity.ContactId = Activity.ContactId;
            activity.MarketingCampaignId = Activity.MarketingCampaignId;
            activity.Type = Activity.Type;
            activity.Subject = Activity.Subject;
            activity.ActivityDate = Activity.ActivityDate;
            activity.Description = Activity.Description;
            activity.Result = Activity.Result;
            activity.MeetingLocation = Activity.MeetingLocation;

            // Aktualizace interních účastníků
            var oldInternalParticipants = await _context.ActivityInternalPersons
                .Where(p => p.ActivityId == activity.Id)
                .ToListAsync();

            _context.ActivityInternalPersons.RemoveRange(oldInternalParticipants);

            foreach (var personId in validInternalIds.Distinct())
            {
                _context.ActivityInternalPersons.Add(new ActivityInternalPerson
                {
                    ActivityId = activity.Id,
                    InternalPersonId = personId
                });
            }

            // Aktualizace účastníků z partnerské firmy
            var oldContactParticipants = await _context.ActivityContactParticipants
                .Where(p => p.ActivityId == activity.Id)
                .ToListAsync();

            _context.ActivityContactParticipants.RemoveRange(oldContactParticipants);

            foreach (var contactId in validContactIds
                         .Where(id => id != Activity.ContactId)
                         .Distinct())
            {
                _context.ActivityContactParticipants.Add(new ActivityContactParticipant
                {
                    ActivityId = activity.Id,
                    ContactId = contactId
                });
            }

            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        public async Task<JsonResult> OnGetContactsAsync(int companyId)
        {
            var contacts = await _context.ContactEmployments
                .Where(e =>
                    e.CompanyId == companyId &&
                    e.IsCurrent &&
                    e.Contact.IsActive &&
                    !e.Contact.IsMerged &&
                    e.Company.IsActive &&
                    !e.Company.IsMerged)
                .Select(e => e.Contact)
                .Distinct()
                .OrderBy(c => c.LastName)
                .ThenBy(c => c.FirstName)
                .Select(c => new
                {
                    id = c.Id,
                    name = c.FirstName + " " + c.LastName
                })
                .ToListAsync();

            var primaryContactId = await _context.ContactEmployments
                .Where(e =>
                    e.CompanyId == companyId &&
                    e.IsCurrent &&
                    e.IsPrimary &&
                    e.Contact.IsActive &&
                    !e.Contact.IsMerged &&
                    e.Company.IsActive &&
                    !e.Company.IsMerged)
                .Select(e => (int?)e.ContactId)
                .FirstOrDefaultAsync();

            return new JsonResult(new
            {
                contacts,
                primaryContactId
            });
        }

        private async Task LoadListsAsync()
        {
            var companies = await _context.Companies
                .Where(c => c.IsActive && !c.IsMerged)
                .OrderBy(c => c.Name)
                .ToListAsync();

            CompaniesList = new SelectList(
                companies,
                "Id",
                "Name",
                Activity.CompanyId);

            PartnerContacts = await _context.ContactEmployments
                .Where(e =>
                    e.CompanyId == Activity.CompanyId &&
                    e.IsCurrent &&
                    e.Contact.IsActive &&
                    !e.Contact.IsMerged &&
                    e.Company.IsActive &&
                    !e.Company.IsMerged)
                .Select(e => e.Contact)
                .Distinct()
                .OrderBy(c => c.LastName)
                .ThenBy(c => c.FirstName)
                .ToListAsync();

            ContactsList = new SelectList(
                PartnerContacts.Select(c => new
                {
                    Id = c.Id,
                    Name = c.FirstName + " " + c.LastName
                }),
                "Id",
                "Name",
                Activity.ContactId);

            var campaigns = await _context.MarketingCampaigns
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            MarketingCampaignsList = new SelectList(
                campaigns,
                "Id",
                "Name",
                Activity.MarketingCampaignId);

            InternalPeople = await _context.InternalPersons
                .Where(p => p.IsActive)
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .ToListAsync();
        }
    }
}
