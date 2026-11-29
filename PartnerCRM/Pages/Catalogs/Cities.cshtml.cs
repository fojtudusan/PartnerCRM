
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Catalogs
{
    public class CitiesModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CitiesModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<City> Cities { get; set; } = new();
        public List<Country> Countries { get; set; } = new();

        [BindProperty]
        public string NewName { get; set; } = string.Empty;

        [BindProperty]
        public string NewPostalCode { get; set; } = string.Empty;

        [BindProperty]
        public string? NewRuianMunicipalityCode { get; set; }

        [BindProperty]
        public int NewCountryId { get; set; }

        public async Task OnGetAsync(string? search)
        {
            await LoadDataAsync(search);
        }

        private async Task LoadDataAsync(string? search = null)
        {
            Countries = await _context.Countries
                .AsNoTracking()
                .OrderByDescending(c => c.IsDefault)
                .ThenBy(c => c.Name)
                .ToListAsync();

            var cities = await _context.Cities
                .AsNoTracking()
                .Include(c => c.Country)
                .OrderBy(c => c.Country.Name)
                .ThenBy(c => c.Name)
                .ThenBy(c => c.PostalCode)
                .ToListAsync();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                cities = cities
                    .Where(c =>
                        c.Name.Contains(search, StringComparison.CurrentCultureIgnoreCase) ||
                        c.PostalCode.Contains(search, StringComparison.CurrentCultureIgnoreCase) ||
                        (c.RuianMunicipalityCode ?? "").Contains(
                            search, StringComparison.CurrentCultureIgnoreCase) ||
                        c.Country.Name.Contains(
                            search, StringComparison.CurrentCultureIgnoreCase))
                    .ToList();
            }

            Cities = cities;
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            NewName = (NewName ?? "").Trim();
            NewPostalCode = (NewPostalCode ?? "").Trim();
            NewRuianMunicipalityCode = NewRuianMunicipalityCode?.Trim();

            if (string.IsNullOrWhiteSpace(NewName))
            {
                TempData["Error"] = "Vyplňte název města.";
                return RedirectToPage();
            }

            if (NewName.Length > 150)
            {
                TempData["Error"] = "Název města může mít maximálně 150 znaků.";
                return RedirectToPage();
            }

            if (string.IsNullOrWhiteSpace(NewPostalCode))
            {
                TempData["Error"] = "Vyplňte PSČ.";
                return RedirectToPage();
            }

            if (NewPostalCode.Length > 10)
            {
                TempData["Error"] = "PSČ může mít maximálně 10 znaků.";
                return RedirectToPage();
            }

            if (NewRuianMunicipalityCode?.Length > 6)
            {
                TempData["Error"] = "Kód RÚIAN může mít maximálně 6 znaků.";
                return RedirectToPage();
            }

            var country = await _context.Countries
                .FirstOrDefaultAsync(c => c.Id == NewCountryId && c.IsActive);

            if (country == null)
            {
                TempData["Error"] = "Vyberte platný aktivní stát.";
                return RedirectToPage();
            }

            bool duplicate = await _context.Cities.AnyAsync(c =>
                c.CountryId == NewCountryId &&
                c.Name.ToUpper() == NewName.ToUpper() &&
                c.PostalCode.ToUpper() == NewPostalCode.ToUpper());

            if (duplicate)
            {
                TempData["Error"] =
                    "Tato kombinace města, PSČ a státu již existuje.";
                return RedirectToPage();
            }

            var city = new City
            {
                Name = NewName,
                PostalCode = NewPostalCode,
                RuianMunicipalityCode = NewRuianMunicipalityCode,
                CountryId = NewCountryId,
                IsActive = true
            };

            _context.Cities.Add(city);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Město a PSČ byly úspěšně přidány.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync(
            int id,
            string name,
            string postalCode,
            string? ruianMunicipalityCode,
            int countryId)
        {
            name = (name ?? "").Trim();
            postalCode = (postalCode ?? "").Trim();
            ruianMunicipalityCode = ruianMunicipalityCode?.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] = "Vyplňte název města.";
                return RedirectToPage();
            }

            if (name.Length > 150)
            {
                TempData["Error"] = "Název města může mít maximálně 150 znaků.";
                return RedirectToPage();
            }

            if (string.IsNullOrWhiteSpace(postalCode))
            {
                TempData["Error"] = "Vyplňte PSČ.";
                return RedirectToPage();
            }

            if (postalCode.Length > 10)
            {
                TempData["Error"] = "PSČ může mít maximálně 10 znaků.";
                return RedirectToPage();
            }

            if (ruianMunicipalityCode?.Length > 6)
            {
                TempData["Error"] = "Kód RÚIAN může mít maximálně 6 znaků.";
                return RedirectToPage();
            }

            var city = await _context.Cities
                .FirstOrDefaultAsync(c => c.Id == id);

            if (city == null)
                return NotFound();

            bool countryExists = await _context.Countries
                .AnyAsync(c => c.Id == countryId);

            if (!countryExists)
            {
                TempData["Error"] = "Vybraný stát neexistuje.";
                return RedirectToPage();
            }

            bool duplicate = await _context.Cities.AnyAsync(c =>
                c.Id != id &&
                c.CountryId == countryId &&
                c.Name.ToUpper() == name.ToUpper() &&
                c.PostalCode.ToUpper() == postalCode.ToUpper());

            if (duplicate)
            {
                TempData["Error"] =
                    "Tato kombinace města, PSČ a státu již existuje.";
                return RedirectToPage();
            }

            city.Name = name;
            city.PostalCode = postalCode;
            city.RuianMunicipalityCode = ruianMunicipalityCode;
            city.CountryId = countryId;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Město a PSČ byly úspěšně upraveny.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleActiveAsync(int id)
        {
            var city = await _context.Cities
                .FirstOrDefaultAsync(c => c.Id == id);

            if (city == null)
                return NotFound();

            city.IsActive = !city.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = city.IsActive
                ? "Město bylo aktivováno."
                : "Město bylo deaktivováno.";

            return RedirectToPage();
        }
    }
}
