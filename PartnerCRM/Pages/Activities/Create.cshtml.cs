
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Activities
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Activity Activity { get; set; } = new();

        [BindProperty]
        public int? ReturnContactId { get; set; }

        [BindProperty]
        public List<int> SelectedInternalPersonIds { get; set; } = new();

        [BindProperty]
        public List<int> SelectedContactParticipantIds { get; set; } = new();

        public SelectList CompaniesList { get; set; } = null!;
        public SelectList ParentActivitiesList { get; set; } = null!;
        public SelectList MarketingCampaignsList { get; set; } = null!;

        public List<InternalPerson> InternalPeople { get; set; } = new();
        public List<Contact> PartnerContacts { get; set; } = new();

        public async Task OnGetAsync(
            int? companyId,
            int? contactId,
            DateTime? activityDate,
            int? parentActivityId,
            int? taskId)
        {
            if (activityDate.HasValue)
                Activity.ActivityDate = activityDate.Value;

            // Aktivita vytvořená z úkolu
            if (taskId.HasValue)
            {
                var task = await _context.Tasks
                    .FirstOrDefaultAsync(t => t.Id == taskId.Value);

                if (task != null)
                {
                    Activity.TaskId = task.Id;

                    if (task.CompanyId.HasValue)
                    {
                        int taskCompanyId = task.CompanyId.Value;

                        var companyExists = await _context.Companies
                            .AnyAsync(c =>
                                c.Id == taskCompanyId &&
                                c.IsActive &&
                                !c.IsMerged);

                        if (companyExists)
                        {
                            Activity.CompanyId = taskCompanyId;

                            if (task.ContactId.HasValue)
                            {
                                int taskContactId = task.ContactId.Value;

                                var contactIsValid =
                                    await _context.ContactEmployments
                                        .AnyAsync(e =>
                                            e.ContactId == taskContactId &&
                                            e.CompanyId == taskCompanyId &&
                                            e.IsCurrent &&
                                            !e.Contact.IsMerged &&
                                            e.Contact.IsActive &&
                                            e.Company.IsActive &&
                                            !e.Company.IsMerged);

                                if (contactIsValid)
                                    Activity.ContactId = taskContactId;
                            }
                        }
                    }
                }
            }
            // Aktivita vytvořená z jiné aktivity
            else if (parentActivityId.HasValue)
            {
                var parent = await _context.Activities
                    .Include(a => a.Company)
                    .FirstOrDefaultAsync(a =>
                        a.Id == parentActivityId.Value &&
                        a.Company.IsActive &&
                        !a.Company.IsMerged);

                if (parent != null)
                {
                    Activity.ParentActivityId = parent.Id;
                    Activity.CompanyId = parent.CompanyId;
                    Activity.ContactId = parent.ContactId;
                }
            }
            // Aktivita vytvořená z detailu kontaktu
            else if (contactId.HasValue)
            {
                var employment = await _context.ContactEmployments
                    .Where(e =>
                        e.ContactId == contactId.Value &&
                        e.IsCurrent &&
                        !e.Contact.IsMerged &&
                        e.Contact.IsActive &&
                        e.Company.IsActive &&
                        !e.Company.IsMerged &&
                        (!companyId.HasValue ||
                         e.CompanyId == companyId.Value))
                    .OrderByDescending(e => e.DateFrom)
                    .FirstOrDefaultAsync();

                if (employment != null)
                {
                    Activity.ContactId = contactId.Value;
                    Activity.CompanyId = employment.CompanyId;
                    ReturnContactId = contactId.Value;
                }
            }
            else if (companyId.HasValue)
            {
                var companyExists = await _context.Companies
                    .AnyAsync(c =>
                        c.Id == companyId.Value &&
                        c.IsActive &&
                        !c.IsMerged);

                if (companyExists)
                {
                    Activity.CompanyId = companyId.Value;
                    Activity.ContactId =
                        await GetPrimaryContactIdAsync(companyId.Value);
                }
            }

            await LoadListsAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Kontrola firmy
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

            // Kontrola vazby na úkol
            if (Activity.TaskId.HasValue)
            {
                var task = await _context.Tasks
                    .FirstOrDefaultAsync(t =>
                        t.Id == Activity.TaskId.Value);

                if (task == null)
                {
                    ModelState.AddModelError(
                        "Activity.TaskId",
                        "Přiřazený úkol neexistuje.");
                }
                else if (task.CompanyId.HasValue &&
                         task.CompanyId != Activity.CompanyId)
                {
                    ModelState.AddModelError(
                        "Activity.CompanyId",
                        "Firma musí odpovídat firmě přiřazeného úkolu.");
                }
            }

            // Kontrola nadřazené aktivity
            if (Activity.ParentActivityId.HasValue)
            {
                var parent = await _context.Activities
                    .FirstOrDefaultAsync(a =>
                        a.Id == Activity.ParentActivityId.Value);

                if (parent == null)
                {
                    ModelState.AddModelError(
                        "Activity.ParentActivityId",
                        "Vybraná nadřazená aktivita neexistuje.");
                }
                else if (parent.CompanyId != Activity.CompanyId)
                {
                    ModelState.AddModelError(
                        "Activity.ParentActivityId",
                        "Nadřazená aktivita musí patřit stejné firmě.");
                }
                else if (parent.Id == Activity.Id)
                {
                    ModelState.AddModelError(
                        "Activity.ParentActivityId",
                        "Aktivita nemůže být sama sobě nadřazená.");
                }
            }

            // Kontrola hlavního kontaktu
            if (Activity.ContactId.HasValue)
            {
                var contactExists = await _context.ContactEmployments
                    .AnyAsync(e =>
                        e.ContactId == Activity.ContactId.Value &&
                        e.CompanyId == Activity.CompanyId &&
                        e.IsCurrent &&
                        !e.Contact.IsMerged &&
                        e.Contact.IsActive &&
                        e.Company.IsActive &&
                        !e.Company.IsMerged);

                if (!contactExists)
                {
                    ModelState.AddModelError(
                        "Activity.ContactId",
                        "Vyberte aktivní kontaktní osobu působící v této firmě.");
                }
            }

            // Kontrola marketingové kampaně
            if (Activity.MarketingCampaignId.HasValue)
            {
                var campaignExists = await _context.MarketingCampaigns
                    .AnyAsync(c =>
                        c.Id == Activity.MarketingCampaignId.Value);

                if (!campaignExists)
                {
                    ModelState.AddModelError(
                        "Activity.MarketingCampaignId",
                        "Vybraná marketingová kampaň neexistuje.");
                }
            }

            // Kontrola interních účastníků GEORGE
            SelectedInternalPersonIds =
                SelectedInternalPersonIds.Distinct().ToList();

            if (SelectedInternalPersonIds.Any())
            {
                var validInternalIds = await _context.InternalPersons
                    .Where(p =>
                        p.IsActive &&
                        SelectedInternalPersonIds.Contains(p.Id))
                    .Select(p => p.Id)
                    .ToListAsync();

                if (validInternalIds.Count != SelectedInternalPersonIds.Count)
                {
                    ModelState.AddModelError(
                        "",
                        "Některá vybraná interní osoba již není aktivní.");
                }
            }

            // Kontrola dalších účastníků partnerské firmy
            SelectedContactParticipantIds =
                SelectedContactParticipantIds.Distinct().ToList();

            if (SelectedContactParticipantIds.Any())
            {
                var validContactIds = await _context.ContactEmployments
                    .Where(e =>
                        e.CompanyId == Activity.CompanyId &&
                        e.IsCurrent &&
                        !e.Contact.IsMerged &&
                        e.Contact.IsActive &&
                        e.Company.IsActive &&
                        !e.Company.IsMerged &&
                        SelectedContactParticipantIds.Contains(e.ContactId))
                    .Select(e => e.ContactId)
                    .Distinct()
                    .ToListAsync();

                if (validContactIds.Count != SelectedContactParticipantIds.Count)
                {
                    ModelState.AddModelError(
                        "",
                        "Některý vybraný účastník již není aktivním kontaktem této firmy.");
                }
            }

            if (!ModelState.IsValid)
            {
                await LoadListsAsync();
                return Page();
            }

            // Uložení aktivity
            _context.Activities.Add(Activity);
            await _context.SaveChangesAsync();

            // Uložení interních účastníků
            foreach (var personId in SelectedInternalPersonIds)
            {
                _context.ActivityInternalPersons.Add(
                    new ActivityInternalPerson
                    {
                        ActivityId = Activity.Id,
                        InternalPersonId = personId
                    });
            }

            // Uložení dalších účastníků partnerské firmy
            foreach (var contactId in SelectedContactParticipantIds)
            {
                _context.ActivityContactParticipants.Add(
                    new ActivityContactParticipant
                    {
                        ActivityId = Activity.Id,
                        ContactId = contactId
                    });
            }

            await _context.SaveChangesAsync();

            // Návrat na detail úkolu
            if (Activity.TaskId.HasValue)
            {
                return RedirectToPage(
                    "/Tasks/Details",
                    new { id = Activity.TaskId.Value });
            }

            // Návrat na detail kontaktu
            if (ReturnContactId.HasValue)
            {
                return RedirectToPage(
                    "/Contacts/Details",
                    new { id = ReturnContactId.Value });
            }

            return RedirectToPage("./Index");
        }

        public async Task<JsonResult> OnGetContactsAsync(int companyId)
        {
            var contacts = await _context.ContactEmployments
                .Where(e =>
                    e.CompanyId == companyId &&
                    e.IsCurrent &&
                    !e.Contact.IsMerged &&
                    e.Contact.IsActive &&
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

            var primaryContactId = await GetPrimaryContactIdAsync(companyId);

            return new JsonResult(new
            {
                contacts,
                primaryContactId
            });
        }

        public async Task<JsonResult> OnGetParentActivityAsync(int id)
        {
            var parent = await _context.Activities
                .FirstOrDefaultAsync(a =>
                    a.Id == id &&
                    a.Company.IsActive &&
                    !a.Company.IsMerged);

            if (parent == null)
                return new JsonResult(null);

            int? contactId = null;

            if (parent.ContactId.HasValue)
            {
                var contactIsValid = await _context.ContactEmployments
                    .AnyAsync(e =>
                        e.ContactId == parent.ContactId.Value &&
                        e.CompanyId == parent.CompanyId &&
                        e.IsCurrent &&
                        !e.Contact.IsMerged &&
                        e.Contact.IsActive &&
                        e.Company.IsActive &&
                        !e.Company.IsMerged);

                if (contactIsValid)
                    contactId = parent.ContactId;
            }

            return new JsonResult(new
            {
                companyId = parent.CompanyId,
                contactId = contactId
            });
        }

        private async Task<int?> GetPrimaryContactIdAsync(int companyId)
        {
            return await _context.ContactEmployments
                .Where(e =>
                    e.CompanyId == companyId &&
                    e.IsCurrent &&
                    e.IsPrimary &&
                    !e.Contact.IsMerged &&
                    e.Contact.IsActive &&
                    e.Company.IsActive &&
                    !e.Company.IsMerged)
                .Select(e => (int?)e.ContactId)
                .FirstOrDefaultAsync();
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

            var activities = await _context.Activities
     .Include(a => a.Company)
     .Where(a =>
         a.IsActive &&
         a.Company.IsActive &&
         !a.Company.IsMerged)
     .OrderByDescending(a => a.ActivityDate)
     .ToListAsync();

            ParentActivitiesList = new SelectList(
                activities.Select(a => new
                {
                    Id = a.Id,
                    Name = a.Subject + " – " + a.Company.Name
                }),
                "Id",
                "Name",
                Activity.ParentActivityId);

            var campaigns = await _context.MarketingCampaigns
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            MarketingCampaignsList = new SelectList(
                campaigns,
                "Id",
                "Name",
                Activity.MarketingCampaignId);

            InternalPeople = await _context.InternalPersons
                .Include(p => p.PositionLookup)
                .Where(p => p.IsActive)
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .ToListAsync();

            if (Activity.CompanyId > 0)
            {
                PartnerContacts = await _context.ContactEmployments
                    .Where(e =>
                        e.CompanyId == Activity.CompanyId &&
                        e.IsCurrent &&
                        !e.Contact.IsMerged &&
                        e.Contact.IsActive &&
                        e.Company.IsActive &&
                        !e.Company.IsMerged)
                    .Select(e => e.Contact)
                    .Distinct()
                    .OrderBy(c => c.LastName)
                    .ThenBy(c => c.FirstName)
                    .ToListAsync();
            }
            else
            {
                PartnerContacts = new List<Contact>();
            }
        }
    }
}
