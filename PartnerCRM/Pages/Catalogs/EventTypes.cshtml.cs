
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Catalogs
{
    public class EventTypesModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EventTypesModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<EventType> EventTypes { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty]
        public string NewName { get; set; } = string.Empty;

        public async Task OnGetAsync()
        {
            await LoadEventTypesAsync();
        }

        private async Task LoadEventTypesAsync()
        {
            var types = await _context.EventTypes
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

            EventTypes = types;
        }

        private bool ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] = "Vyplňte název typu akce.";
                return false;
            }

            if (name.Length > 100)
            {
                TempData["Error"] =
                    "Název typu akce může mít maximálně 100 znaků.";

                return false;
            }

            return true;
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            NewName = NewName?.Trim() ?? string.Empty;

            if (!ValidateName(NewName))
                return RedirectToPage();

            bool exists = await _context.EventTypes
                .AnyAsync(t => t.Name.ToLower() == NewName.ToLower());

            if (exists)
            {
                TempData["Error"] =
                    $"Typ akce „{NewName}“ již existuje.";

                return RedirectToPage();
            }

            var eventType = new EventType
            {
                Name = NewName,
                IsActive = true
            };

            _context.EventTypes.Add(eventType);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "Typ akce se nepodařilo uložit.";

                return RedirectToPage();
            }

            TempData["Success"] = "Typ akce byl úspěšně přidán.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync(
            int id,
            string name)
        {
            name = name?.Trim() ?? string.Empty;

            if (!ValidateName(name))
                return RedirectToPage();

            var eventType = await _context.EventTypes
                .FirstOrDefaultAsync(t => t.Id == id);

            if (eventType == null)
                return NotFound();

            bool exists = await _context.EventTypes
                .AnyAsync(t =>
                    t.Id != id &&
                    t.Name.ToLower() == name.ToLower());

            if (exists)
            {
                TempData["Error"] =
                    $"Typ akce „{name}“ již používá jiná položka.";

                return RedirectToPage();
            }

            eventType.Name = name;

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

            TempData["Success"] = "Typ akce byl upraven.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleActiveAsync(int id)
        {
            var eventType = await _context.EventTypes
                .FirstOrDefaultAsync(t => t.Id == id);

            if (eventType == null)
                return NotFound();

            eventType.IsActive = !eventType.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = eventType.IsActive
                ? "Typ akce byl aktivován."
                : "Typ akce byl deaktivován.";

            return RedirectToPage();
        }
    }
}
