
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Companies
{
    public class AddContactModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public AddContactModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Company Company { get; set; } = null!;

        public SelectList ContactsList { get; set; } = null!;

        public SelectList PositionsList { get; set; } = null!;

        [BindProperty]
        public int ContactId { get; set; }

        [BindProperty]
        public int? ContactPositionId { get; set; }

        [BindProperty]
        public DateTime DateFrom { get; set; } = DateTime.Today;

        [BindProperty]
        public bool IsPrimary { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            if (!await LoadDataAsync(id))
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var company = await _context.Companies
                .FirstOrDefaultAsync(c =>
                    c.Id == id &&
                    !c.IsMerged);

            if (company == null)
                return NotFound();

            var contactExists = await _context.Contacts
                .AnyAsync(c =>
                    c.Id == ContactId &&
                    !c.IsMerged &&
                    c.IsActive);

            if (!contactExists)
            {
                ModelState.AddModelError(
                    nameof(ContactId),
                    "Vyberte platný aktivní kontakt.");
            }

            var alreadyExists = await _context.ContactEmployments
                .AnyAsync(e =>
                    e.ContactId == ContactId &&
                    e.CompanyId == id &&
                    e.IsCurrent);

            if (alreadyExists)
            {
                ModelState.AddModelError(
                    nameof(ContactId),
                    "Tento kontakt již v dané firmě aktivně působí.");
            }

            if (ContactPositionId.HasValue)
            {
                var positionExists = await _context.ContactPositions
                    .AnyAsync(p =>
                        p.Id == ContactPositionId.Value &&
                        p.IsActive);

                if (!positionExists)
                {
                    ModelState.AddModelError(
                        nameof(ContactPositionId),
                        "Vyberte platnou pracovní pozici.");
                }
            }

            if (DateFrom == default)
            {
                ModelState.AddModelError(
                    nameof(DateFrom),
                    "Vyplňte datum začátku působení.");
            }

            if (!ModelState.IsValid)
            {
                if (!await LoadDataAsync(id))
                    return NotFound();

                return Page();
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                if (IsPrimary)
                {
                    var previousPrimary = await _context.ContactEmployments
                        .Where(e =>
                            e.CompanyId == id &&
                            e.IsCurrent &&
                            e.IsPrimary)
                        .ToListAsync();

                    foreach (var previous in previousPrimary)
                    {
                        previous.IsPrimary = false;
                    }
                }

                var selectedPosition = ContactPositionId.HasValue
                    ? await _context.ContactPositions
                        .FirstOrDefaultAsync(p =>
                            p.Id == ContactPositionId.Value)
                    : null;

                var employment = new ContactEmployment
                {
                    ContactId = ContactId,
                    CompanyId = id,

                    ContactPositionId = ContactPositionId,

                    // Zachování textové hodnoty kvůli starším částem aplikace
                    Position = selectedPosition?.Name,

                    DateFrom = DateFrom,
                    IsCurrent = true,
                    IsPrimary = IsPrimary
                };

                _context.ContactEmployments.Add(employment);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }

            TempData["SuccessMessage"] =
                "Existující kontakt byl úspěšně přidán k firmě.";

            return RedirectToPage("./Details", new { id });
        }

        private async Task<bool> LoadDataAsync(int id)
        {
            var company = await _context.Companies
                .FirstOrDefaultAsync(c =>
                    c.Id == id &&
                    !c.IsMerged);

            if (company == null)
                return false;

            Company = company;

            var contacts = await _context.Contacts
                .Where(c => !c.IsMerged && c.IsActive)
                .OrderBy(c => c.LastName)
                .ThenBy(c => c.FirstName)
                .ToListAsync();

            ContactsList = new SelectList(
                contacts,
                "Id",
                "LastName",
                ContactId);

            var positions = await _context.ContactPositions
                .Where(p => p.IsActive)
                .OrderBy(p => p.Name)
                .ToListAsync();

            PositionsList = new SelectList(
                positions,
                "Id",
                "Name",
                ContactPositionId);

            return true;
        }
    }
}
