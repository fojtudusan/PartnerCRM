
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Events
{
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Event Event { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var eventItem = await _context.Events
                .AsNoTracking()
                .Include(e => e.Leader)
                .FirstOrDefaultAsync(e => e.Id == id && e.IsActive);

            if (eventItem == null)
            {
                return NotFound();
            }

            Event = eventItem;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var eventItem = await _context.Events
                .FirstOrDefaultAsync(e => e.Id == id);

            if (eventItem == null)
            {
                return NotFound();
            }

            if (!eventItem.IsActive)
            {
                return RedirectToPage("./Index");
            }

            // Pouze deaktivace – žádné fyzické mazání
            eventItem.IsActive = false;

            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
