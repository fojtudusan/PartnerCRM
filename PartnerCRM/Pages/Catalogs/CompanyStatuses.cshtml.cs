
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Catalogs
{
    public class CompanyStatusesModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CompanyStatusesModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<CompanyStatus> CompanyStatuses { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty]
        public string NewName { get; set; } = string.Empty;

        private static readonly string[] DefaultStatuses =
        {
            "Zavedená",
            "Oslovená"
        };

        public async Task OnGetAsync()
        {
            await SeedStatusesAsync();
            await LoadStatusesAsync();
        }

        private async Task SeedStatusesAsync()
        {
            if (await _context.CompanyStatuses.AnyAsync())
                return;

            foreach (string name in DefaultStatuses)
            {
                _context.CompanyStatuses.Add(new CompanyStatus
                {
                    Name = name,
                    IsActive = true
                });
            }

            await _context.SaveChangesAsync();
        }

        private async Task LoadStatusesAsync()
        {
            var statuses = await _context.CompanyStatuses
                .AsNoTracking()
                .OrderBy(s => s.Name)
                .ToListAsync();

            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                string search = SearchTerm.Trim();

                statuses = statuses
                    .Where(s => s.Name.Contains(
                        search,
                        StringComparison.CurrentCultureIgnoreCase))
                    .ToList();
            }

            CompanyStatuses = statuses;
        }

        private bool ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] = "Vyplňte název stavu firmy.";
                return false;
            }

            if (name.Length > 100)
            {
                TempData["Error"] =
                    "Název stavu může mít maximálně 100 znaků.";

                return false;
            }

            return true;
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            NewName = NewName?.Trim() ?? string.Empty;

            if (!ValidateName(NewName))
                return RedirectToPage();

            bool exists = await _context.CompanyStatuses
                .AnyAsync(s => s.Name.ToLower() == NewName.ToLower());

            if (exists)
            {
                TempData["Error"] =
                    $"Stav firmy „{NewName}“ již existuje.";

                return RedirectToPage();
            }

            _context.CompanyStatuses.Add(new CompanyStatus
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
                TempData["Error"] = "Stav firmy se nepodařilo uložit.";
                return RedirectToPage();
            }

            TempData["Success"] = "Stav firmy byl úspěšně přidán.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync(int id, string name)
        {
            name = name?.Trim() ?? string.Empty;

            if (!ValidateName(name))
                return RedirectToPage();

            var status = await _context.CompanyStatuses
                .FirstOrDefaultAsync(s => s.Id == id);

            if (status == null)
                return NotFound();

            bool exists = await _context.CompanyStatuses
                .AnyAsync(s =>
                    s.Id != id &&
                    s.Name.ToLower() == name.ToLower());

            if (exists)
            {
                TempData["Error"] =
                    $"Stav firmy „{name}“ již existuje.";

                return RedirectToPage();
            }

            status.Name = name;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Změny se nepodařilo uložit.";
                return RedirectToPage();
            }

            TempData["Success"] = "Stav firmy byl upraven.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleActiveAsync(int id)
        {
            var status = await _context.CompanyStatuses
                .FirstOrDefaultAsync(s => s.Id == id);

            if (status == null)
                return NotFound();

            status.IsActive = !status.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = status.IsActive
                ? "Stav firmy byl aktivován."
                : "Stav firmy byl deaktivován.";

            return RedirectToPage();
        }
    }
}
