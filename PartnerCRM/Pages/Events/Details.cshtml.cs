
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Events
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Event Event { get; set; } = null!;

        public IList<CrmTask> Tasks { get; set; }
            = new List<CrmTask>();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var eventItem = await _context.Events
                .AsNoTracking()
                .Include(e => e.Leader)
                .Include(e => e.EventTypeLookup)
                .Include(e => e.MarketingCampaign)
                .Include(e => e.Participants)
                    .ThenInclude(p => p.InternalPerson)
                        .ThenInclude(p => p!.PositionLookup)
                .Include(e => e.ExternalParticipants)
                    .ThenInclude(p => p.Contact)
                .Include(e => e.Attachments)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (eventItem == null)
            {
                return NotFound();
            }

            Event = eventItem;

            Tasks = await _context.Tasks
                .AsNoTracking()
                .Include(t => t.Company)
                .Include(t => t.Contact)
                .Where(t => t.EventId == id && t.IsActive)
                .OrderBy(t => t.DueDate)
                .ToListAsync();

            return Page();
        }
    }
}
