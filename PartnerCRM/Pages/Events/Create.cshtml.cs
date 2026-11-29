
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Events
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Event Event { get; set; } = new();

        [BindProperty]
        public List<int> SelectedParticipantIds { get; set; } = new();

        [BindProperty]
        public List<int> SelectedExternalParticipantIds { get; set; } = new();

        public SelectList? Leaders { get; set; }

        public SelectList? EventTypes { get; set; }

        public List<InternalPerson> AvailableParticipants { get; set; } = new();

        public List<Contact> AvailableContacts { get; set; } = new();

        public async Task OnGetAsync()
        {
            Event.StartDate = DateTime.Now;
            Event.EndDate = Event.StartDate.AddHours(1);

            await LoadLeadersAsync();
            await LoadParticipantsAsync();
            await LoadEventTypesAsync();
            await LoadContactsAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Event.EndDate < Event.StartDate)
            {
                ModelState.AddModelError(
                    "Event.EndDate",
                    "Konec akce nemůže být před jejím začátkem.");
            }

            // Ověření vybraného typu akce
            bool eventTypeExists = await _context.EventTypes
                .AnyAsync(t =>
                    t.Id == Event.EventTypeId &&
                    t.IsActive);

            if (!eventTypeExists)
            {
                ModelState.AddModelError(
                    "Event.EventTypeId",
                    "Vyberte platný aktivní typ akce.");
            }

            // Ověření vedoucího akce
            bool leaderExists = await _context.InternalPersons
                .AnyAsync(p =>
                    p.Id == Event.LeaderId &&
                    p.IsActive);

            if (!leaderExists)
            {
                ModelState.AddModelError(
                    "Event.LeaderId",
                    "Vyberte platného aktivního vedoucího akce.");
            }

            // Odstranění duplicit interních účastníků
            SelectedParticipantIds = SelectedParticipantIds
                .Distinct()
                .ToList();

            var selectedPeople = await _context.InternalPersons
                .Where(p =>
                    SelectedParticipantIds.Contains(p.Id) &&
                    p.IsActive)
                .ToListAsync();

            if (selectedPeople.Count != SelectedParticipantIds.Count)
            {
                ModelState.AddModelError(
                    "SelectedParticipantIds",
                    "Některý z vybraných účastníků již není aktivní nebo neexistuje.");
            }

            // Odstranění duplicit externích účastníků
            SelectedExternalParticipantIds = SelectedExternalParticipantIds
                .Distinct()
                .ToList();

            // Ověření externích kontaktů a jejich aktuálního působení
            var selectedContacts = await _context.ContactEmployments
                .Where(e =>
                    SelectedExternalParticipantIds.Contains(e.ContactId) &&
                    e.IsCurrent &&
                    !e.Contact.IsMerged &&
                    e.Contact.IsActive &&
                    e.Company.IsActive &&
                    !e.Company.IsMerged)
                .Select(e => e.Contact)
                .Distinct()
                .ToListAsync();

            if (selectedContacts.Count != SelectedExternalParticipantIds.Count)
            {
                ModelState.AddModelError(
                    "SelectedExternalParticipantIds",
                    "Některý vybraný kontakt již není aktivní nebo nemá aktuální působení v aktivní firmě.");
            }

            if (!ModelState.IsValid)
            {
                await LoadLeadersAsync();
                await LoadParticipantsAsync();
                await LoadEventTypesAsync();
                await LoadContactsAsync();

                return Page();
            }

            Event.CreatedAt = DateTime.Now;

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                _context.Events.Add(Event);

                await _context.SaveChangesAsync();

                // Uložení interních účastníků GEORGE
                if (selectedPeople.Any())
                {
                    var participants = selectedPeople.Select(person =>
                        new EventParticipant
                        {
                            EventId = Event.Id,
                            InternalPersonId = person.Id
                        });

                    _context.EventParticipants.AddRange(participants);
                }

                // Uložení skutečných externích účastníků
                if (selectedContacts.Any())
                {
                    var externalParticipants = selectedContacts.Select(contact =>
                        new EventExternalParticipant
                        {
                            EventId = Event.Id,
                            ContactId = contact.Id
                        });

                    _context.EventExternalParticipants.AddRange(
                        externalParticipants);
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }

            return RedirectToPage("./Index");
        }

        private async Task LoadLeadersAsync()
        {
            var people = await _context.InternalPersons
                .Where(p => p.IsActive)
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .Select(p => new
                {
                    p.Id,
                    FullName = p.FirstName + " " + p.LastName
                })
                .ToListAsync();

            Leaders = new SelectList(
                people,
                "Id",
                "FullName");
        }

        private async Task LoadParticipantsAsync()
        {
            AvailableParticipants = await _context.InternalPersons
                .Where(p => p.IsActive)
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .ToListAsync();
        }

        private async Task LoadEventTypesAsync()
        {
            var types = await _context.EventTypes
                .Where(t => t.IsActive)
                .OrderBy(t => t.Name)
                .ToListAsync();

            EventTypes = new SelectList(
                types,
                "Id",
                "Name",
                Event.EventTypeId);
        }

        private async Task LoadContactsAsync()
        {
            AvailableContacts = await _context.ContactEmployments
                .Where(e =>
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
    }
}
