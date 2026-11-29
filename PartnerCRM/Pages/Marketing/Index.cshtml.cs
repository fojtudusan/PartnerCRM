
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Marketing
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<MarketingCampaign> Campaigns { get; set; } = new();
        public List<EmailTemplate> EmailTemplates { get; set; } = new();
        public List<MarketingCampaignStatus> CampaignStatuses { get; set; } = new();

        public int? ActivityId { get; set; }
        public int? TaskId { get; set; }

        public async Task OnGetAsync(int? activityId, int? taskId)
        {
            ActivityId = activityId;
            TaskId = taskId;

            Campaigns = await _context.MarketingCampaigns
                .Include(c => c.EmailTemplate)
                .Include(c => c.Recipients)
                .Include(c => c.MarketingCampaignStatus)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            EmailTemplates = await _context.EmailTemplates
                .Where(e => e.IsActive)
                .OrderBy(e => e.Name)
                .ToListAsync();

            CampaignStatuses = await _context.MarketingCampaignStatuses
                .Where(s => s.IsActive)
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAddAsync(
            string name,
            string? description,
            int? emailTemplateId,
            int? marketingCampaignStatusId,
            int? activityId,
            int? taskId)
        {
            name = name?.Trim() ?? string.Empty;

            if (activityId.HasValue && taskId.HasValue)
            {
                TempData["Error"] =
                    "Marketingovou akci lze přiřadit buď k aktivitě, nebo k úkolu.";

                return RedirectToPage();
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] = "Vyplňte název marketingové akce.";
                return RedirectToPage(new { activityId, taskId });
            }

            if (name.Length > 150)
            {
                TempData["Error"] = "Název může mít maximálně 150 znaků.";
                return RedirectToPage(new { activityId, taskId });
            }

            if (description?.Length > 1000)
            {
                TempData["Error"] = "Popis může mít maximálně 1000 znaků.";
                return RedirectToPage(new { activityId, taskId });
            }

            if (emailTemplateId.HasValue)
            {
                bool templateExists = await _context.EmailTemplates
                    .AnyAsync(e => e.Id == emailTemplateId.Value && e.IsActive);

                if (!templateExists)
                {
                    TempData["Error"] =
                        "Vybraná e-mailová šablona neexistuje nebo není aktivní.";

                    return RedirectToPage(new { activityId, taskId });
                }
            }

            // Výchozí stav nové kampaně je V přípravě.
            MarketingCampaignStatus? campaignStatus = null;

            if (marketingCampaignStatusId.HasValue)
            {
                campaignStatus = await _context.MarketingCampaignStatuses
                    .FirstOrDefaultAsync(s =>
                        s.Id == marketingCampaignStatusId.Value &&
                        s.IsActive);

                if (campaignStatus == null)
                {
                    TempData["Error"] =
                        "Vybraný stav kampaně neexistuje nebo není aktivní.";

                    return RedirectToPage(new { activityId, taskId });
                }
            }
            else
            {
                campaignStatus = await _context.MarketingCampaignStatuses
                    .FirstOrDefaultAsync(s =>
                        s.Name == "V přípravě" &&
                        s.IsActive);
            }

            if (campaignStatus == null)
            {
                TempData["Error"] =
                    "V číselníku stavů marketingových kampaní chybí aktivní stav V přípravě.";

                return RedirectToPage(new { activityId, taskId });
            }

            Activity? activity = null;
            CrmTask? task = null;

            if (activityId.HasValue)
            {
                activity = await _context.Activities
                    .FirstOrDefaultAsync(a => a.Id == activityId.Value);

                if (activity == null)
                {
                    TempData["Error"] =
                        "Aktivita, ke které chcete kampaň přiřadit, neexistuje.";

                    return RedirectToPage();
                }

                if (activity.MarketingCampaignId.HasValue)
                {
                    TempData["Error"] =
                        "Tato aktivita již má přiřazenou marketingovou akci.";

                    return RedirectToPage(
                        "/Activities/Details",
                        new { id = activity.Id });
                }
            }

            if (taskId.HasValue)
            {
                task = await _context.Tasks
                    .FirstOrDefaultAsync(t => t.Id == taskId.Value);

                if (task == null)
                {
                    TempData["Error"] =
                        "Úkol, ke kterému chcete kampaň přiřadit, neexistuje.";

                    return RedirectToPage();
                }

                if (task.MarketingCampaignId.HasValue)
                {
                    TempData["Error"] =
                        "Tento úkol již má přiřazenou marketingovou akci.";

                    return RedirectToPage(
                        "/Tasks/Details",
                        new { id = task.Id });
                }
            }

            var campaign = new MarketingCampaign
            {
                Name = name,
                Description = description?.Trim(),
                EmailTemplateId = emailTemplateId,
                MarketingCampaignStatusId = campaignStatus.Id,
                MarketingCampaignStatus = campaignStatus,
                Status = campaignStatus.Name,
                CreatedAt = DateTime.Now
            };

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                _context.MarketingCampaigns.Add(campaign);
                await _context.SaveChangesAsync();

                if (activity != null)
                {
                    activity.MarketingCampaignId = campaign.Id;
                }

                if (task != null)
                {
                    task.MarketingCampaignId = campaign.Id;
                }

                if (activity != null || task != null)
                {
                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }

            TempData["Success"] = "Marketingová akce byla vytvořena.";

            if (activity != null)
            {
                return RedirectToPage(
                    "/Activities/Details",
                    new { id = activity.Id });
            }

            if (task != null)
            {
                return RedirectToPage(
                    "/Tasks/Details",
                    new { id = task.Id });
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var campaign = await _context.MarketingCampaigns
                .Include(c => c.Recipients)
                .Include(c => c.MarketingCampaignStatus)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (campaign == null)
                return NotFound();

            string currentStatus =
                campaign.MarketingCampaignStatus?.Name ?? campaign.Status;

            if (currentStatus != "V přípravě" &&
                currentStatus != "Příprava")
            {
                TempData["Error"] =
                    "Smazat lze pouze marketingovou akci ve stavu V přípravě.";

                return RedirectToPage();
            }

            _context.MarketingCampaigns.Remove(campaign);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Marketingová akce byla smazána.";

            return RedirectToPage();
        }
    }
}
