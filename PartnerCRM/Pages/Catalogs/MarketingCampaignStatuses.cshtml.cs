
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Catalogs
{
    public class MarketingCampaignStatusesModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public MarketingCampaignStatusesModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<MarketingCampaignStatus> MarketingCampaignStatuses
        { get; set; } = new();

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
            var statuses = await _context.MarketingCampaignStatuses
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

            MarketingCampaignStatuses = statuses;
        }

        private bool ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] =
                    "Vyplňte název stavu marketingové kampaně.";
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

            bool exists = await _context.MarketingCampaignStatuses
                .AnyAsync(s => s.Name.ToLower() == NewName.ToLower());

            if (exists)
            {
                TempData["Error"] =
                    $"Stav „{NewName}“ již existuje.";

                return RedirectToPage();
            }

            var status = new MarketingCampaignStatus
            {
                Name = NewName,
                IsActive = true
            };

            _context.MarketingCampaignStatuses.Add(status);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "Stav marketingové kampaně se nepodařilo uložit.";

                return RedirectToPage();
            }

            TempData["Success"] =
                "Stav marketingové kampaně byl úspěšně přidán.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync(int id, string name)
        {
            name = name?.Trim() ?? string.Empty;

            if (!ValidateName(name))
                return RedirectToPage();

            var status = await _context.MarketingCampaignStatuses
                .FirstOrDefaultAsync(s => s.Id == id);

            if (status == null)
                return NotFound();

            bool exists = await _context.MarketingCampaignStatuses
                .AnyAsync(s =>
                    s.Id != id &&
                    s.Name.ToLower() == name.ToLower());

            if (exists)
            {
                TempData["Error"] =
                    $"Stav „{name}“ již používá jiná položka.";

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

            TempData["Success"] =
                "Stav marketingové kampaně byl upraven.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleActiveAsync(int id)
        {
            var status = await _context.MarketingCampaignStatuses
                .FirstOrDefaultAsync(s => s.Id == id);

            if (status == null)
                return NotFound();

            status.IsActive = !status.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = status.IsActive
                ? "Stav marketingové kampaně byl aktivován."
                : "Stav marketingové kampaně byl deaktivován.";

            return RedirectToPage();
        }
    }
}
