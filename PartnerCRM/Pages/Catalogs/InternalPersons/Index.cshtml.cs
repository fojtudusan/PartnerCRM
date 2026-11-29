
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Catalogs
{
    public class InternalPersonsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public InternalPersonsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<InternalPerson> InternalPersons { get; set; } = new();

        public SelectList? ContactPositions { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty]
        public string NewFirstName { get; set; } = string.Empty;

        [BindProperty]
        public string NewLastName { get; set; } = string.Empty;

        [BindProperty]
        public int? NewContactPositionId { get; set; }

        [BindProperty]
        public string? NewEmail { get; set; }

        [BindProperty]
        public string? NewPhone { get; set; }

        public async Task OnGetAsync()
        {
            await LoadContactPositionsAsync();
            await LoadInternalPersonsAsync();
        }

        private async Task LoadContactPositionsAsync()
        {
            var positions = await _context.ContactPositions
                .AsNoTracking()
                .Where(p => p.IsActive)
                .OrderBy(p => p.Name)
                .ToListAsync();

            ContactPositions = new SelectList(
                positions,
                "Id",
                "Name");
        }

        private async Task LoadInternalPersonsAsync()
        {
            var persons = await _context.InternalPersons
                .AsNoTracking()
                .Include(p => p.PositionLookup)
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .ToListAsync();

            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                string search = SearchTerm.Trim();

                persons = persons
                    .Where(p =>
                        p.FirstName.Contains(
                            search,
                            StringComparison.CurrentCultureIgnoreCase) ||

                        p.LastName.Contains(
                            search,
                            StringComparison.CurrentCultureIgnoreCase) ||

                        (p.FirstName + " " + p.LastName).Contains(
                            search,
                            StringComparison.CurrentCultureIgnoreCase) ||

                        (p.PositionLookup?.Name ?? "").Contains(
                            search,
                            StringComparison.CurrentCultureIgnoreCase) ||

                        (p.Email ?? "").Contains(
                            search,
                            StringComparison.CurrentCultureIgnoreCase))
                    .ToList();
            }

            InternalPersons = persons;
        }

        private bool ValidatePerson(
            string firstName,
            string lastName,
            string? email)
        {
            if (string.IsNullOrWhiteSpace(firstName))
            {
                TempData["Error"] = "Vyplňte jméno.";
                return false;
            }

            if (firstName.Length > 100)
            {
                TempData["Error"] = "Jméno může mít maximálně 100 znaků.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(lastName))
            {
                TempData["Error"] = "Vyplňte příjmení.";
                return false;
            }

            if (lastName.Length > 100)
            {
                TempData["Error"] = "Příjmení může mít maximálně 100 znaků.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(email) &&
                !new System.ComponentModel.DataAnnotations.EmailAddressAttribute()
                    .IsValid(email))
            {
                TempData["Error"] = "Zadejte platnou e-mailovou adresu.";
                return false;
            }

            if (email?.Length > 150)
            {
                TempData["Error"] = "E-mail může mít maximálně 150 znaků.";
                return false;
            }

            return true;
        }

        private async Task<bool> ValidatePositionAsync(int? positionId)
        {
            if (!positionId.HasValue)
                return true;

            bool exists = await _context.ContactPositions
                .AnyAsync(p =>
                    p.Id == positionId.Value &&
                    p.IsActive);

            if (!exists)
            {
                TempData["Error"] =
                    "Vybraná pracovní pozice neexistuje nebo není aktivní.";

                return false;
            }

            return true;
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            NewFirstName = NewFirstName?.Trim() ?? string.Empty;
            NewLastName = NewLastName?.Trim() ?? string.Empty;
            NewEmail = NewEmail?.Trim();
            NewPhone = NewPhone?.Trim();

            if (!ValidatePerson(NewFirstName, NewLastName, NewEmail))
                return RedirectToPage();

            if (!await ValidatePositionAsync(NewContactPositionId))
                return RedirectToPage();

            if (NewPhone?.Length > 30)
            {
                TempData["Error"] = "Telefon může mít maximálně 30 znaků.";
                return RedirectToPage();
            }

            var person = new InternalPerson
            {
                FirstName = NewFirstName,
                LastName = NewLastName,
                ContactPositionId = NewContactPositionId,
                Email = NewEmail,
                Phone = NewPhone,
                IsActive = true
            };

            _context.InternalPersons.Add(person);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Interní osobu se nepodařilo uložit.";
                return RedirectToPage();
            }

            TempData["Success"] = "Interní osoba byla úspěšně přidána.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync(
            int id,
            string firstName,
            string lastName,
            int? contactPositionId,
            string? email,
            string? phone)
        {
            firstName = firstName?.Trim() ?? string.Empty;
            lastName = lastName?.Trim() ?? string.Empty;
            email = email?.Trim();
            phone = phone?.Trim();

            if (!ValidatePerson(firstName, lastName, email))
                return RedirectToPage();

            if (!await ValidatePositionAsync(contactPositionId))
                return RedirectToPage();

            if (phone?.Length > 30)
            {
                TempData["Error"] = "Telefon může mít maximálně 30 znaků.";
                return RedirectToPage();
            }

            var person = await _context.InternalPersons
                .FirstOrDefaultAsync(p => p.Id == id);

            if (person == null)
                return NotFound();

            person.FirstName = firstName;
            person.LastName = lastName;
            person.ContactPositionId = contactPositionId;
            person.Email = email;
            person.Phone = phone;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Změny se nepodařilo uložit.";
                return RedirectToPage();
            }

            TempData["Success"] = "Údaje interní osoby byly upraveny.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleActiveAsync(int id)
        {
            var person = await _context.InternalPersons
                .FirstOrDefaultAsync(p => p.Id == id);

            if (person == null)
                return NotFound();

            person.IsActive = !person.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = person.IsActive
                ? "Interní osoba byla aktivována."
                : "Interní osoba byla deaktivována.";

            return RedirectToPage();
        }
    }
}
