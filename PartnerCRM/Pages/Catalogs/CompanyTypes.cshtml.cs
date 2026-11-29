
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Catalogs
{
    public class CompanyTypesModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CompanyTypesModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<CompanyType> CompanyTypes { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty]
        public string NewName { get; set; } = string.Empty;

        public async Task OnGetAsync()
        {
            await LoadCompanyTypesAsync();
        }

        private async Task LoadCompanyTypesAsync()
        {
            var types = await _context.CompanyTypes
                .AsNoTracking()
                .OrderBy(t => t.Name)
                .ToListAsync();

            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                string search = SearchTerm.Trim();

                types = types
                    .Where(t => t.Name.Contains(
                        search,
                        StringComparison.CurrentCultureIgnoreCase))
                    .ToList();
            }

            CompanyTypes = types;
        }

        private bool ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] = "Vyplňte název typu firmy.";
                return false;
            }

            if (name.Length > 100)
            {
                TempData["Error"] =
                    "Název typu firmy může mít maximálně 100 znaků.";

                return false;
            }

            return true;
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            NewName = NewName?.Trim() ?? string.Empty;

            if (!ValidateName(NewName))
                return RedirectToPage();

            bool exists = await _context.CompanyTypes
                .AnyAsync(t => t.Name.ToLower() == NewName.ToLower());

            if (exists)
            {
                TempData["Error"] =
                    $"Typ firmy „{NewName}“ již existuje.";

                return RedirectToPage();
            }

            var companyType = new CompanyType
            {
                Name = NewName,
                IsActive = true
            };

            _context.CompanyTypes.Add(companyType);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "Typ firmy se nepodařilo uložit.";

                return RedirectToPage();
            }

            TempData["Success"] = "Typ firmy byl úspěšně přidán.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync(
            int id,
            string name)
        {
            name = name?.Trim() ?? string.Empty;

            if (!ValidateName(name))
                return RedirectToPage();

            var companyType = await _context.CompanyTypes
                .FirstOrDefaultAsync(t => t.Id == id);

            if (companyType == null)
                return NotFound();

            bool exists = await _context.CompanyTypes
                .AnyAsync(t =>
                    t.Id != id &&
                    t.Name.ToLower() == name.ToLower());

            if (exists)
            {
                TempData["Error"] =
                    $"Typ firmy „{name}“ již používá jiná položka.";

                return RedirectToPage();
            }

            companyType.Name = name;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "Změny se nepodařilo uložit.";

                return RedirectToPage();
            }

            TempData["Success"] = "Typ firmy byl upraven.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleActiveAsync(int id)
        {
            var companyType = await _context.CompanyTypes
                .FirstOrDefaultAsync(t => t.Id == id);

            if (companyType == null)
                return NotFound();

            companyType.IsActive = !companyType.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = companyType.IsActive
                ? "Typ firmy byl aktivován."
                : "Typ firmy byl deaktivován.";

            return RedirectToPage();
        }
    }
}
