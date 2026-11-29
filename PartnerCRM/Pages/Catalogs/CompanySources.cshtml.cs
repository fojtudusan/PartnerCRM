
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Catalogs
{
    public class CompanySourcesModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CompanySourcesModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<CompanySource> Sources { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty]
        public string NewName { get; set; } = string.Empty;

        private static readonly string[] DefaultSources =
        {
            "MSV",
            "PVV",
            "Výstava / veletrh",
            "Konference",
            "Obchodní jednání",
            "Doporučení",
            "Webové stránky",
            "Jiný zdroj"
        };

        public async Task OnGetAsync()
        {
            await SeedSourcesAsync();
            await LoadSourcesAsync();
        }

        private async Task SeedSourcesAsync()
        {
            if (await _context.CompanySources.AnyAsync())
                return;

            foreach (string name in DefaultSources)
            {
                _context.CompanySources.Add(new CompanySource
                {
                    Name = name,
                    IsActive = true
                });
            }

            await _context.SaveChangesAsync();
        }

        private async Task LoadSourcesAsync()
        {
            var sources = await _context.CompanySources
                .AsNoTracking()
                .OrderBy(s => s.Name)
                .ToListAsync();

            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                string search = SearchTerm.Trim();

                sources = sources
                    .Where(s => s.Name.Contains(
                        search,
                        StringComparison.CurrentCultureIgnoreCase))
                    .ToList();
            }

            Sources = sources;
        }

        private bool ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] = "Vyplňte název zdroje.";
                return false;
            }

            if (name.Length > 150)
            {
                TempData["Error"] =
                    "Název zdroje může mít maximálně 150 znaků.";

                return false;
            }

            return true;
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            NewName = NewName?.Trim() ?? string.Empty;

            if (!ValidateName(NewName))
                return RedirectToPage();

            bool exists = await _context.CompanySources
                .AnyAsync(s => s.Name.ToLower() == NewName.ToLower());

            if (exists)
            {
                TempData["Error"] =
                    $"Zdroj „{NewName}“ již existuje.";

                return RedirectToPage();
            }

            _context.CompanySources.Add(new CompanySource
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
                TempData["Error"] = "Zdroj se nepodařilo uložit.";
                return RedirectToPage();
            }

            TempData["Success"] = "Zdroj byl úspěšně přidán.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync(int id, string name)
        {
            name = name?.Trim() ?? string.Empty;

            if (!ValidateName(name))
                return RedirectToPage();

            var source = await _context.CompanySources
                .FirstOrDefaultAsync(s => s.Id == id);

            if (source == null)
                return NotFound();

            bool exists = await _context.CompanySources
                .AnyAsync(s =>
                    s.Id != id &&
                    s.Name.ToLower() == name.ToLower());

            if (exists)
            {
                TempData["Error"] =
                    $"Zdroj „{name}“ již existuje.";

                return RedirectToPage();
            }

            source.Name = name;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Změny se nepodařilo uložit.";
                return RedirectToPage();
            }

            TempData["Success"] = "Zdroj byl upraven.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleActiveAsync(int id)
        {
            var source = await _context.CompanySources
                .FirstOrDefaultAsync(s => s.Id == id);

            if (source == null)
                return NotFound();

            source.IsActive = !source.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = source.IsActive
                ? "Zdroj byl aktivován."
                : "Zdroj byl deaktivován.";

            return RedirectToPage();
        }
    }
}
