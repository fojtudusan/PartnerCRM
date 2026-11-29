
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Catalogs
{
    public class CrmTaskStatusesModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CrmTaskStatusesModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<CrmTaskStatus> CrmTaskStatuses { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty]
        public string NewName { get; set; } = string.Empty;

        public async Task OnGetAsync()
        {
            await LoadStatusesAsync();
        }

        private async Task LoadStatusesAsync()
        {
            var statuses = await _context.CrmTaskStatuses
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

            CrmTaskStatuses = statuses;
        }

        private bool ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] = "Vyplňte název stavu úkolu.";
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

            bool exists = await _context.CrmTaskStatuses
                .AnyAsync(s => s.Name.ToLower() == NewName.ToLower());

            if (exists)
            {
                TempData["Error"] =
                    $"Stav úkolu „{NewName}“ již existuje.";

                return RedirectToPage();
            }

            var status = new CrmTaskStatus
            {
                Name = NewName,
                IsActive = true
            };

            _context.CrmTaskStatuses.Add(status);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "Stav úkolu se nepodařilo uložit.";

                return RedirectToPage();
            }

            TempData["Success"] = "Stav úkolu byl úspěšně přidán.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync(int id, string name)
        {
            name = name?.Trim() ?? string.Empty;

            if (!ValidateName(name))
                return RedirectToPage();

            var status = await _context.CrmTaskStatuses
                .FirstOrDefaultAsync(s => s.Id == id);

            if (status == null)
                return NotFound();

            bool exists = await _context.CrmTaskStatuses
                .AnyAsync(s =>
                    s.Id != id &&
                    s.Name.ToLower() == name.ToLower());

            if (exists)
            {
                TempData["Error"] =
                    $"Stav úkolu „{name}“ již používá jiná položka.";

                return RedirectToPage();
            }

            status.Name = name;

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

            TempData["Success"] = "Stav úkolu byl upraven.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleActiveAsync(int id)
        {
            var status = await _context.CrmTaskStatuses
                .FirstOrDefaultAsync(s => s.Id == id);

            if (status == null)
                return NotFound();

            status.IsActive = !status.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = status.IsActive
                ? "Stav úkolu byl aktivován."
                : "Stav úkolu byl deaktivován.";

            return RedirectToPage();
        }
    }
}
