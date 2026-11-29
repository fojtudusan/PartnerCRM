
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Catalogs
{
    public class CountriesModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CountriesModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Country> Countries { get; set; } = new();

        [BindProperty]
        public string NewName { get; set; } = string.Empty;

        [BindProperty]
        public string NewCode2 { get; set; } = string.Empty;

        [BindProperty]
        public string NewCode3 { get; set; } = string.Empty;

        [BindProperty]
        public bool NewIsDefault { get; set; }

        public async Task OnGetAsync(string? search)
        {
            await LoadCountriesAsync(search);
        }

        private async Task LoadCountriesAsync(string? search = null)
        {
            var countries = await _context.Countries
                .AsNoTracking()
                .OrderByDescending(c => c.IsDefault)
                .ThenBy(c => c.Name)
                .ToListAsync();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                countries = countries
                    .Where(c =>
                        c.Name.Contains(
                            search,
                            StringComparison.CurrentCultureIgnoreCase) ||
                        c.Code2.Contains(
                            search,
                            StringComparison.CurrentCultureIgnoreCase) ||
                        c.Code3.Contains(
                            search,
                            StringComparison.CurrentCultureIgnoreCase))
                    .ToList();
            }

            Countries = countries;
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            NewName = (NewName ?? "").Trim();
            NewCode2 = (NewCode2 ?? "").Trim().ToUpperInvariant();
            NewCode3 = (NewCode3 ?? "").Trim().ToUpperInvariant();

            if (string.IsNullOrWhiteSpace(NewName))
            {
                TempData["Error"] = "Vyplňte název státu.";
                return RedirectToPage();
            }

            if (NewName.Length > 100)
            {
                TempData["Error"] = "Název státu může mít maximálně 100 znaků.";
                return RedirectToPage();
            }

            if (NewCode2.Length > 2 || NewCode3.Length > 3)
            {
                TempData["Error"] = "ISO kódy mají neplatnou délku.";
                return RedirectToPage();
            }

            if (await _context.Countries.AnyAsync(c =>
                c.Name.ToUpper() == NewName.ToUpper()))
            {
                TempData["Error"] = "Stát s tímto názvem již existuje.";
                return RedirectToPage();
            }

            if (!string.IsNullOrWhiteSpace(NewCode2) &&
                await _context.Countries.AnyAsync(c =>
                    c.Code2.ToUpper() == NewCode2))
            {
                TempData["Error"] = "Tento kód ISO 3166-1 alpha-2 již používá jiný stát.";
                return RedirectToPage();
            }

            if (!string.IsNullOrWhiteSpace(NewCode3) &&
                await _context.Countries.AnyAsync(c =>
                    c.Code3.ToUpper() == NewCode3))
            {
                TempData["Error"] = "Tento kód ISO 3166-1 alpha-3 již používá jiný stát.";
                return RedirectToPage();
            }

            if (NewIsDefault)
            {
                var currentDefault = await _context.Countries
                    .Where(c => c.IsDefault)
                    .ToListAsync();

                foreach (var country in currentDefault)
                    country.IsDefault = false;
            }

            var newCountry = new Country
            {
                Name = NewName,
                Code2 = NewCode2,
                Code3 = NewCode3,
                IsDefault = NewIsDefault,
                IsActive = true
            };

            _context.Countries.Add(newCountry);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Stát byl úspěšně přidán.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync(
            int id,
            string name,
            string? code2,
            string? code3,
            bool isDefault)
        {
            name = (name ?? "").Trim();
            code2 = (code2 ?? "").Trim().ToUpperInvariant();
            code3 = (code3 ?? "").Trim().ToUpperInvariant();

            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] = "Vyplňte název státu.";
                return RedirectToPage();
            }

            if (name.Length > 100)
            {
                TempData["Error"] = "Název státu může mít maximálně 100 znaků.";
                return RedirectToPage();
            }

            if (code2.Length > 2 || code3.Length > 3)
            {
                TempData["Error"] = "ISO kódy mají neplatnou délku.";
                return RedirectToPage();
            }

            var country = await _context.Countries
                .FirstOrDefaultAsync(c => c.Id == id);

            if (country == null)
                return NotFound();

            if (await _context.Countries.AnyAsync(c =>
                c.Id != id &&
                c.Name.ToUpper() == name.ToUpper()))
            {
                TempData["Error"] = "Jiný stát s tímto názvem již existuje.";
                return RedirectToPage();
            }

            if (!string.IsNullOrWhiteSpace(code2) &&
                await _context.Countries.AnyAsync(c =>
                    c.Id != id &&
                    c.Code2.ToUpper() == code2))
            {
                TempData["Error"] = "Tento kód ISO 3166-1 alpha-2 již používá jiný stát.";
                return RedirectToPage();
            }

            if (!string.IsNullOrWhiteSpace(code3) &&
                await _context.Countries.AnyAsync(c =>
                    c.Id != id &&
                    c.Code3.ToUpper() == code3))
            {
                TempData["Error"] = "Tento kód ISO 3166-1 alpha-3 již používá jiný stát.";
                return RedirectToPage();
            }

            if (isDefault)
            {
                var currentDefaults = await _context.Countries
                    .Where(c => c.IsDefault && c.Id != id)
                    .ToListAsync();

                foreach (var item in currentDefaults)
                    item.IsDefault = false;
            }

            country.Name = name;
            country.Code2 = code2;
            country.Code3 = code3;
            country.IsDefault = isDefault;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Stát byl úspěšně upraven.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleActiveAsync(int id)
        {
            var country = await _context.Countries
                .FirstOrDefaultAsync(c => c.Id == id);

            if (country == null)
                return NotFound();

            if (country.IsActive && country.IsDefault)
            {
                TempData["Error"] =
                    "Výchozí stát nelze deaktivovat. Nejprve nastavte jiný stát jako výchozí.";
                return RedirectToPage();
            }

            country.IsActive = !country.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = country.IsActive
                ? "Stát byl aktivován."
                : "Stát byl deaktivován.";

            return RedirectToPage();
        }
    }
}
