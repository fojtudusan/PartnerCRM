
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Catalogs
{
    public class ContactPositionsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public ContactPositionsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<ContactPosition> ContactPositions { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty]
        public string NewName { get; set; } = string.Empty;

        public async Task OnGetAsync()
        {
            await LoadContactPositionsAsync();
        }

        private async Task LoadContactPositionsAsync()
        {
            var positions = await _context.ContactPositions
                .AsNoTracking()
                .OrderBy(p => p.Name)
                .ToListAsync();

            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                string search = SearchTerm.Trim();

                positions = positions
                    .Where(p => p.Name.Contains(
                        search,
                        StringComparison.CurrentCultureIgnoreCase))
                    .ToList();
            }

            ContactPositions = positions;
        }

        private bool ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] = "Vyplňte název pracovní pozice.";
                return false;
            }

            if (name.Length > 100)
            {
                TempData["Error"] =
                    "Název pracovní pozice může mít maximálně 100 znaků.";

                return false;
            }

            return true;
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            NewName = NewName?.Trim() ?? string.Empty;

            if (!ValidateName(NewName))
                return RedirectToPage();

            bool exists = await _context.ContactPositions
                .AnyAsync(p => p.Name.ToLower() == NewName.ToLower());

            if (exists)
            {
                TempData["Error"] =
                    $"Pracovní pozice „{NewName}“ již existuje.";

                return RedirectToPage();
            }

            var position = new ContactPosition
            {
                Name = NewName,
                IsActive = true
            };

            _context.ContactPositions.Add(position);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "Pracovní pozici se nepodařilo uložit.";

                return RedirectToPage();
            }

            TempData["Success"] =
                "Pracovní pozice byla úspěšně přidána.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync(
            int id,
            string name)
        {
            name = name?.Trim() ?? string.Empty;

            if (!ValidateName(name))
                return RedirectToPage();

            var position = await _context.ContactPositions
                .FirstOrDefaultAsync(p => p.Id == id);

            if (position == null)
                return NotFound();

            bool exists = await _context.ContactPositions
                .AnyAsync(p =>
                    p.Id != id &&
                    p.Name.ToLower() == name.ToLower());

            if (exists)
            {
                TempData["Error"] =
                    $"Pracovní pozici „{name}“ již používá jiná položka.";

                return RedirectToPage();
            }

            position.Name = name;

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

            TempData["Success"] = "Pracovní pozice byla upravena.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleActiveAsync(int id)
        {
            var position = await _context.ContactPositions
                .FirstOrDefaultAsync(p => p.Id == id);

            if (position == null)
                return NotFound();

            position.IsActive = !position.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = position.IsActive
                ? "Pracovní pozice byla aktivována."
                : "Pracovní pozice byla deaktivována.";

            return RedirectToPage();
        }
    }
}
