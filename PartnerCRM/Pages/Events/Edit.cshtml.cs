
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Events
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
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

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var eventItem = await _context.Events
                .Include(e => e.Participants)
                    .ThenInclude(p => p.InternalPerson)
                .Include(e => e.ExternalParticipants)
                    .ThenInclude(p => p.Contact)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (eventItem == null)
            {
                return NotFound();
            }

            Event = eventItem;

            // Načtení již přiřazených aktivních interních účastníků
            SelectedParticipantIds = Event.Participants
                .Where(p => p.InternalPerson != null &&
                            p.InternalPerson.IsActive)
                .Select(p => p.InternalPersonId)
                .ToList();

            // Načtení již přiřazených aktivních externích účastníků
            SelectedExternalParticipantIds = Event.ExternalParticipants
                .Where(p => p.Contact != null &&
                            p.Contact.IsActive &&
                            !p.Contact.IsMerged)
                .Select(p => p.ContactId)
                .ToList();

            await LoadLeadersAsync();
            await LoadParticipantsAsync();
            await LoadEventTypesAsync();
            await LoadContactsAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            if (id != Event.Id)
            {
                return BadRequest();
            }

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

            // Ověření vybraných externích kontaktů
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

            var existingEvent = await _context.Events
                .Include(e => e.Participants)
                    .ThenInclude(p => p.InternalPerson)
                .Include(e => e.ExternalParticipants)
                    .ThenInclude(p => p.Contact)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (existingEvent == null)
            {
                return NotFound();
            }

            // Aktualizace základních údajů
            existingEvent.Name = Event.Name;
            existingEvent.EventTypeId = Event.EventTypeId;
            existingEvent.StartDate = Event.StartDate;
            existingEvent.EndDate = Event.EndDate;
            existingEvent.Location = Event.Location;
            existingEvent.Address = Event.Address;
            existingEvent.Organizer = Event.Organizer;
            existingEvent.LeaderId = Event.LeaderId;
            existingEvent.Status = Event.Status;
            existingEvent.Description = Event.Description;

            // Synchronizace interních účastníků
            // Neaktivní osoby zachováváme.

            var activeExistingParticipants = existingEvent.Participants
                .Where(p => p.InternalPerson != null &&
                            p.InternalPerson.IsActive)
                .ToList();

            var participantsToRemove = activeExistingParticipants
                .Where(p => !SelectedParticipantIds.Contains(p.InternalPersonId))
                .ToList();

            _context.EventParticipants.RemoveRange(participantsToRemove);

            var existingParticipantIds = existingEvent.Participants
                .Select(p => p.InternalPersonId)
                .ToHashSet();

            var participantsToAdd = selectedPeople
                .Where(p => !existingParticipantIds.Contains(p.Id))
                .Select(p => new EventParticipant
                {
                    EventId = existingEvent.Id,
                    InternalPersonId = p.Id
                })
                .ToList();

            _context.EventParticipants.AddRange(participantsToAdd);

            // Synchronizace externích účastníků
            // Neaktivní kontakty zachováváme.

            var activeExistingExternalParticipants = existingEvent.ExternalParticipants
                .Where(p => p.Contact != null &&
                            p.Contact.IsActive &&
                            !p.Contact.IsMerged)
                .ToList();

            var externalParticipantsToRemove = activeExistingExternalParticipants
                .Where(p => !SelectedExternalParticipantIds.Contains(p.ContactId))
                .ToList();

            _context.EventExternalParticipants.RemoveRange(
                externalParticipantsToRemove);

            var existingExternalParticipantIds = existingEvent.ExternalParticipants
                .Select(p => p.ContactId)
                .ToHashSet();

            var externalParticipantsToAdd = selectedContacts
                .Where(c => !existingExternalParticipantIds.Contains(c.Id))
                .Select(c => new EventExternalParticipant
                {
                    EventId = existingEvent.Id,
                    ContactId = c.Id
                })
                .ToList();

            _context.EventExternalParticipants.AddRange(
                externalParticipantsToAdd);

            // Ostatní vazby a datum vytvoření zachováváme.

            await _context.SaveChangesAsync();

            return RedirectToPage("./Details", new { id = id });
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
                "FullName",
                Event.LeaderId);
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
