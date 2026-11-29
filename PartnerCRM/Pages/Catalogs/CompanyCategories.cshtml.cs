
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Catalogs
{
    public class CompanyCategoriesModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CompanyCategoriesModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<CompanyCategory> Categories { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty]
        public string NewName { get; set; } = string.Empty;

        private static readonly string[] DefaultCategories =
        {
            "A",
            "B",
            "C",
            "TOP"
        };

        public async Task OnGetAsync()
        {
            await SeedCategoriesAsync();
            await LoadCategoriesAsync();
        }

        private async Task SeedCategoriesAsync()
        {
            if (await _context.CompanyCategories.AnyAsync())
                return;

            foreach (string name in DefaultCategories)
            {
                _context.CompanyCategories.Add(new CompanyCategory
                {
                    Name = name,
                    IsActive = true
                });
            }

            await _context.SaveChangesAsync();
        }

        private async Task LoadCategoriesAsync()
        {
            var categories = await _context.CompanyCategories
                .AsNoTracking()
                .OrderBy(c => c.Name == "TOP" ? "ZZZ" : c.Name)
                .ToListAsync();

            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                string search = SearchTerm.Trim();

                categories = categories
                    .Where(c => c.Name.Contains(
                        search,
                        StringComparison.CurrentCultureIgnoreCase))
                    .ToList();
            }

            Categories = categories;
        }

        private bool ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] = "Vyplňte název kategorie.";
                return false;
            }

            if (name.Length > 100)
            {
                TempData["Error"] =
                    "Název kategorie může mít maximálně 100 znaků.";

                return false;
            }

            return true;
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            NewName = NewName?.Trim() ?? string.Empty;

            if (!ValidateName(NewName))
                return RedirectToPage();

            bool exists = await _context.CompanyCategories
                .AnyAsync(c => c.Name.ToLower() == NewName.ToLower());

            if (exists)
            {
                TempData["Error"] =
                    $"Kategorie „{NewName}“ již existuje.";

                return RedirectToPage();
            }

            _context.CompanyCategories.Add(new CompanyCategory
            {
                Name = NewName,
                IsActive = true
            });

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Kategorii se nepodařilo uložit.";
                return RedirectToPage();
            }

            TempData["Success"] = "Kategorie byla úspěšně přidána.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync(int id, string name)
        {
            name = name?.Trim() ?? string.Empty;

            if (!ValidateName(name))
                return RedirectToPage();

            var category = await _context.CompanyCategories
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return NotFound();

            bool exists = await _context.CompanyCategories
                .AnyAsync(c =>
                    c.Id != id &&
                    c.Name.ToLower() == name.ToLower());

            if (exists)
            {
                TempData["Error"] =
                    $"Kategorie „{name}“ již existuje.";

                return RedirectToPage();
            }

            category.Name = name;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Změny se nepodařilo uložit.";
                return RedirectToPage();
            }

            TempData["Success"] = "Kategorie byla upravena.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleActiveAsync(int id)
        {
            var category = await _context.CompanyCategories
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return NotFound();

            category.IsActive = !category.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = category.IsActive
                ? "Kategorie byla aktivována."
                : "Kategorie byla deaktivována.";

            return RedirectToPage();
        }
    }
}
