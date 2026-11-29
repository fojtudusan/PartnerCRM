
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Catalogs
{
    public class CompanyOperationTypesModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CompanyOperationTypesModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<CompanyOperationType> OperationTypes { get; set; }
            = new List<CompanyOperationType>();

        [BindProperty]
        public CompanyOperationType Input { get; set; } = new();

        [BindProperty]
        public int EditId { get; set; }

        [BindProperty]
        public string? SearchTerm { get; set; }

        public async Task OnGetAsync()
        {
            await SeedAsync();
            await LoadOperationTypesAsync();
        }

        private async Task SeedAsync()
        {
            if (await _context.CompanyOperationTypes.AnyAsync())
                return;

            string[] names =
            {
                "Automatizovaná výroba",
                "Distribuční centra",
                "Sériová výroba",
                "Sériová výroba a intralogistika",
                "Síť kuchyní a restaurací",
                "Sklad a expedice",
                "Výroba",
                "Výroba a logistika",
                "Výroba a montáž",
                "Výroba značky Crocodille",
                "Výroba, distribuce a vývoj zařízení",
                "Zakázková a sériová výroba",
                "Zakázková výroba"
            };

            foreach (var name in names)
            {
                _context.CompanyOperationTypes.Add(new CompanyOperationType
                {
                    Name = name,
                    IsActive = true
                });
            }

            await _context.SaveChangesAsync();
        }

        private async Task LoadOperationTypesAsync()
        {
            var query = _context.CompanyOperationTypes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                query = query.Where(x => x.Name.Contains(SearchTerm));
            }

            OperationTypes = await query
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            Input.Name = Input.Name?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(Input.Name))
            {
                TempData["Error"] = "Zadejte název typu provozu.";
                return RedirectToPage();
            }

            bool exists = await _context.CompanyOperationTypes
                .AnyAsync(x => x.Name.ToLower() == Input.Name.ToLower());

            if (exists)
            {
                TempData["Error"] = "Tento typ provozu již existuje.";
                return RedirectToPage();
            }

            _context.CompanyOperationTypes.Add(new CompanyOperationType
            {
                Name = Input.Name,
                IsActive = true
            });

            await _context.SaveChangesAsync();

            TempData["Success"] = "Typ provozu byl úspěšně přidán.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync()
        {
            Input.Name = Input.Name?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(Input.Name))
            {
                TempData["Error"] = "Zadejte název typu provozu.";
                return RedirectToPage();
            }

            var operationType = await _context.CompanyOperationTypes
                .FirstOrDefaultAsync(x => x.Id == EditId);

            if (operationType == null)
            {
                TempData["Error"] = "Typ provozu nebyl nalezen.";
                return RedirectToPage();
            }

            bool exists = await _context.CompanyOperationTypes
                .AnyAsync(x =>
                    x.Id != EditId &&
                    x.Name.ToLower() == Input.Name.ToLower());

            if (exists)
            {
                TempData["Error"] = "Tento typ provozu již existuje.";
                return RedirectToPage();
            }

            operationType.Name = Input.Name;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Typ provozu byl upraven.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleAsync(int id)
        {
            var operationType = await _context.CompanyOperationTypes
                .FirstOrDefaultAsync(x => x.Id == id);

            if (operationType == null)
            {
                TempData["Error"] = "Typ provozu nebyl nalezen.";
                return RedirectToPage();
            }

            operationType.IsActive = !operationType.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = operationType.IsActive
                ? "Typ provozu byl aktivován."
                : "Typ provozu byl deaktivován.";

            return RedirectToPage();
        }
    }
}
