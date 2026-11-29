
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Catalogs
{
    public class ActivityTypesModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public ActivityTypesModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<ActivityType> ActivityTypes { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty]
        public string NewName { get; set; } = string.Empty;

        public async Task OnGetAsync()
        {
            await LoadActivityTypesAsync();
        }

        private async Task LoadActivityTypesAsync()
        {
            var types = await _context.ActivityTypes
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

            ActivityTypes = types;
        }

        private bool ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] = "Vyplňte název typu aktivity.";
                return false;
            }

            if (name.Length > 100)
            {
                TempData["Error"] =
                    "Název typu aktivity může mít maximálně 100 znaků.";

                return false;
            }

            return true;
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            NewName = NewName?.Trim() ?? string.Empty;

            if (!ValidateName(NewName))
                return RedirectToPage();

            bool exists = await _context.ActivityTypes
                .AnyAsync(t => t.Name.ToLower() == NewName.ToLower());

            if (exists)
            {
                TempData["Error"] =
                    $"Typ aktivity „{NewName}“ již existuje.";

                return RedirectToPage();
            }

            var activityType = new ActivityType
            {
                Name = NewName,
                IsActive = true
            };

            _context.ActivityTypes.Add(activityType);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "Typ aktivity se nepodařilo uložit.";

                return RedirectToPage();
            }

            TempData["Success"] = "Typ aktivity byl úspěšně přidán.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync(
            int id,
            string name)
        {
            name = name?.Trim() ?? string.Empty;

            if (!ValidateName(name))
                return RedirectToPage();

            var activityType = await _context.ActivityTypes
                .FirstOrDefaultAsync(t => t.Id == id);

            if (activityType == null)
                return NotFound();

            bool exists = await _context.ActivityTypes
                .AnyAsync(t =>
                    t.Id != id &&
                    t.Name.ToLower() == name.ToLower());

            if (exists)
            {
                TempData["Error"] =
                    $"Typ aktivity „{name}“ již používá jiná položka.";

                return RedirectToPage();
            }

            activityType.Name = name;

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

            TempData["Success"] = "Typ aktivity byl upraven.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleActiveAsync(int id)
        {
            var activityType = await _context.ActivityTypes
                .FirstOrDefaultAsync(t => t.Id == id);

            if (activityType == null)
                return NotFound();

            activityType.IsActive = !activityType.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = activityType.IsActive
                ? "Typ aktivity byl aktivován."
                : "Typ aktivity byl deaktivován.";

            return RedirectToPage();
        }
    }
}
