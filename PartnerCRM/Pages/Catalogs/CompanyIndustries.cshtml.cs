
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Catalogs
{
    public class CompanyIndustriesModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CompanyIndustriesModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<CompanyIndustry> Industries { get; set; }
            = new List<CompanyIndustry>();

        [BindProperty]
        public CompanyIndustry Input { get; set; } = new();

        [BindProperty]
        public int EditId { get; set; }

        [BindProperty]
        public string? SearchTerm { get; set; }

        public async Task OnGetAsync()
        {
            await SeedAsync();
            await LoadIndustriesAsync();
        }

        private async Task SeedAsync()
        {
            if (await _context.CompanyIndustries.AnyAsync())
                return;

            string[] names =
            {
                "Automobilový průmysl",
                "Gastronomie a catering",
                "Gumárenský průmysl",
                "Kovovýroba",
                "Logistika a 3PL",
                "Logistika a e-commerce",
                "Obuvnický průmysl",
                "Plastikářský průmysl",
                "Potravinářský průmysl",
                "Strojírenská výroba"
            };

            foreach (var name in names)
            {
                _context.CompanyIndustries.Add(new CompanyIndustry
                {
                    Name = name,
                    IsActive = true
                });
            }

            await _context.SaveChangesAsync();
        }

        private async Task LoadIndustriesAsync()
        {
            var query = _context.CompanyIndustries.AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                query = query.Where(x =>
                    x.Name.Contains(SearchTerm));
            }

            Industries = await query
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            Input.Name = Input.Name?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(Input.Name))
            {
                TempData["Error"] = "Zadejte název oboru firmy.";
                return RedirectToPage();
            }

            bool exists = await _context.CompanyIndustries
                .AnyAsync(x => x.Name.ToLower() == Input.Name.ToLower());

            if (exists)
            {
                TempData["Error"] = "Tento obor firmy již existuje.";
                return RedirectToPage();
            }

            _context.CompanyIndustries.Add(new CompanyIndustry
            {
                Name = Input.Name,
                IsActive = true
            });

            await _context.SaveChangesAsync();

            TempData["Success"] = "Obor firmy byl úspěšně přidán.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync()
        {
            Input.Name = Input.Name?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(Input.Name))
            {
                TempData["Error"] = "Zadejte název oboru firmy.";
                return RedirectToPage();
            }

            var industry = await _context.CompanyIndustries
                .FirstOrDefaultAsync(x => x.Id == EditId);

            if (industry == null)
            {
                TempData["Error"] = "Obor firmy nebyl nalezen.";
                return RedirectToPage();
            }

            bool exists = await _context.CompanyIndustries
                .AnyAsync(x =>
                    x.Id != EditId &&
                    x.Name.ToLower() == Input.Name.ToLower());

            if (exists)
            {
                TempData["Error"] = "Tento obor firmy již existuje.";
                return RedirectToPage();
            }

            industry.Name = Input.Name;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Obor firmy byl upraven.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleAsync(int id)
        {
            var industry = await _context.CompanyIndustries
                .FirstOrDefaultAsync(x => x.Id == id);

            if (industry == null)
            {
                TempData["Error"] = "Obor firmy nebyl nalezen.";
                return RedirectToPage();
            }

            industry.IsActive = !industry.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = industry.IsActive
                ? "Obor firmy byl aktivován."
                : "Obor firmy byl deaktivován.";

            return RedirectToPage();
        }
    }
}
