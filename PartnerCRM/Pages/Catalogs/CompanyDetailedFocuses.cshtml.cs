
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Catalogs
{
    public class CompanyDetailedFocusesModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CompanyDetailedFocusesModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<CompanyDetailedFocus> DetailedFocuses { get; set; }
            = new List<CompanyDetailedFocus>();

        [BindProperty]
        public CompanyDetailedFocus Input { get; set; } = new();

        [BindProperty]
        public int EditId { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        public async Task OnGetAsync()
        {
            await SeedAsync();
            await LoadDetailedFocusesAsync();
        }

        private async Task SeedAsync()
        {
            if (await _context.CompanyDetailedFocuses.AnyAsync())
                return;

            string[] names =
            {
                "Pneumatiky",
                "Umělá střeva / potravinářské obaly",
                "Plastové obaly a technické díly",
                "Kovoobrábění a kovové díly",
                "Průmyslová výroba obědů, distribuce jídel, vývoj vlastní gastro techniky",
                "Tlakové lití hliníku",
                "Světlomety, světelná technika a elektronika",
                "Distribuční centra a fulfillment",
                "Lisování a tváření kovů pro automotive",
                "Antivibrační pryžové a plastové díly",
                "Chlazené bagety, sendviče a pizza",
                "Chlazená a mražená pizza",
                "Broušení, frézování a tepelné zpracování oceli",
                "Obuv s PUR nástřikem",
                "Skladování, fulfillment, copacking a doprava",
                "Výroba vozů a komponent",
                "Cyklistické pláště a galusky",
                "Plechové výrobky, profily a kovový nábytek",
                "Závodní a školní stravování",
                "Automotive komponenty",
                "Velkoplošné plastové díly pro automotive",
                "Automotiv SW, HW",
                "Výzkumná laboratoř kybernetiky a robotiky (VUT Brno)",
                "Chemie pro povrchové úpravy kovů",
                "Elektromotory a aktuátory",
                "CNC obráběcí stroje – prodej a servis",
                "Projekty a stavba výrobních linek a strojů",
                "Inženýrský vývoj pro automotive (SW, HW)",
                "Robotická pracoviště, aplikovaný výzkum",
                "CNC obráběcí stroje a automaty",
                "Průmyslový SW pro papírenství",
                "Automatizace a robotická pracoviště",
                "Vývoj strojů, simulace, FEM, měření",
                "Elektro servis, dodávky náhradních dílů",
                "Bezpečnost AI",
                "Robotická pracoviště KUKA, bin picking",
                "Automatizace výroby",
                "Obor neuveden",
                "Zprostředkování strojírenských zakázek",
                "Robotika (obsah rozhovoru k ověření)"
            };

            foreach (var name in names)
            {
                _context.CompanyDetailedFocuses.Add(
                    new CompanyDetailedFocus
                    {
                        Name = name,
                        IsActive = true
                    });
            }

            await _context.SaveChangesAsync();
        }

        private async Task LoadDetailedFocusesAsync()
        {
            var query = _context.CompanyDetailedFocuses.AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                query = query.Where(x => x.Name.Contains(SearchTerm));
            }

            DetailedFocuses = await query
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            Input.Name = Input.Name?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(Input.Name))
            {
                TempData["Error"] = "Zadejte název detailního zaměření.";
                return RedirectToPage();
            }

            if (Input.Name.Length > 500)
            {
                TempData["Error"] = "Název může mít maximálně 500 znaků.";
                return RedirectToPage();
            }

            bool exists = await _context.CompanyDetailedFocuses
                .AnyAsync(x => x.Name.ToLower() == Input.Name.ToLower());

            if (exists)
            {
                TempData["Error"] = "Toto detailní zaměření již existuje.";
                return RedirectToPage();
            }

            _context.CompanyDetailedFocuses.Add(new CompanyDetailedFocus
            {
                Name = Input.Name,
                IsActive = true
            });

            await _context.SaveChangesAsync();

            TempData["Success"] = "Detailní zaměření bylo úspěšně přidáno.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync()
        {
            Input.Name = Input.Name?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(Input.Name))
            {
                TempData["Error"] = "Zadejte název detailního zaměření.";
                return RedirectToPage();
            }

            if (Input.Name.Length > 500)
            {
                TempData["Error"] = "Název může mít maximálně 500 znaků.";
                return RedirectToPage();
            }

            var focus = await _context.CompanyDetailedFocuses
                .FirstOrDefaultAsync(x => x.Id == EditId);

            if (focus == null)
            {
                TempData["Error"] = "Detailní zaměření nebylo nalezeno.";
                return RedirectToPage();
            }

            bool exists = await _context.CompanyDetailedFocuses
                .AnyAsync(x =>
                    x.Id != EditId &&
                    x.Name.ToLower() == Input.Name.ToLower());

            if (exists)
            {
                TempData["Error"] = "Toto detailní zaměření již existuje.";
                return RedirectToPage();
            }

            focus.Name = Input.Name;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Detailní zaměření bylo upraveno.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleAsync(int id)
        {
            var focus = await _context.CompanyDetailedFocuses
                .FirstOrDefaultAsync(x => x.Id == id);

            if (focus == null)
            {
                TempData["Error"] = "Detailní zaměření nebylo nalezeno.";
                return RedirectToPage();
            }

            focus.IsActive = !focus.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = focus.IsActive
                ? "Detailní zaměření bylo aktivováno."
                : "Detailní zaměření bylo deaktivováno.";

            return RedirectToPage();
        }
    }
}
