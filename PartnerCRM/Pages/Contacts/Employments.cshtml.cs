
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Contacts
{
    public class EmploymentsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EmploymentsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public int CompanyId { get; set; }

        [BindProperty]
        public int? ContactPositionId { get; set; }

        [BindProperty]
        public DateTime DateFrom { get; set; } = DateTime.Today;

        [BindProperty]
        public bool IsPrimary { get; set; }

        public Contact Contact { get; set; } = null!;

        public IList<ContactEmployment> Employments { get; set; }
            = new List<ContactEmployment>();

        public SelectList CompaniesList { get; set; } = null!;

        public SelectList PositionsList { get; set; } = null!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            if (!await LoadDataAsync(id))
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAddAsync(int id)
        {
            var contact = await _context.Contacts
                .FirstOrDefaultAsync(c =>
                    c.Id == id &&
                    !c.IsMerged &&
                    c.IsActive);

            if (contact == null)
                return NotFound();

            var companyExists = await _context.Companies
                .AnyAsync(c =>
                    c.Id == CompanyId &&
                    !c.IsMerged);

            if (!companyExists)
            {
                ModelState.AddModelError(
                    nameof(CompanyId),
                    "Vyberte platnou aktivní firmu.");
            }

            var alreadyExists = await _context.ContactEmployments
                .AnyAsync(e =>
                    e.ContactId == id &&
                    e.CompanyId == CompanyId &&
                    e.IsCurrent);

            if (alreadyExists)
            {
                ModelState.AddModelError(
                    nameof(CompanyId),
                    "Kontakt již má v této firmě evidované aktivní působení.");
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
                await LoadDataAsync(id);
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
                            e.CompanyId == CompanyId &&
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
                    ContactId = id,
                    CompanyId = CompanyId,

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
                "Nové působení kontaktu bylo přidáno.";

            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostEndAsync(
            int id,
            int employmentId)
        {
            var contactIsActive = await _context.Contacts
                .AnyAsync(c =>
                    c.Id == id &&
                    !c.IsMerged &&
                    c.IsActive);

            if (!contactIsActive)
                return NotFound();

            var employment = await _context.ContactEmployments
                .FirstOrDefaultAsync(e =>
                    e.Id == employmentId &&
                    e.ContactId == id &&
                    e.IsCurrent);

            if (employment == null)
                return NotFound();

            employment.IsCurrent = false;
            employment.DateTo = DateTime.Today;
            employment.IsPrimary = false;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Působení kontaktu bylo ukončeno.";

            return RedirectToPage(new { id });
        }

        private async Task<bool> LoadDataAsync(int id)
        {
            var contact = await _context.Contacts
                .Include(c => c.Company)
                .FirstOrDefaultAsync(c =>
                    c.Id == id &&
                    !c.IsMerged);

            if (contact == null)
                return false;

            Contact = contact;

            Employments = await _context.ContactEmployments
                .Where(e => e.ContactId == id)
                .Include(e => e.Company)
                .Include(e => e.PositionLookup)
                .OrderByDescending(e => e.IsCurrent)
                .ThenByDescending(e => e.DateFrom)
                .ToListAsync();

            var companies = await _context.Companies
                .Where(c => !c.IsMerged)
                .OrderBy(c => c.Name)
                .ToListAsync();

            CompaniesList = new SelectList(
                companies,
                "Id",
                "Name",
                CompanyId);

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
