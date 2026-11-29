using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Contacts
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Contact Contact { get; set; } = null!;

        public IList<Activity> Activities { get; set; }
            = new List<Activity>();

        public IList<CrmTask> TaskItems { get; set; }
            = new List<CrmTask>();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var contact = await _context.Contacts
                .Include(c => c.Employments)
                    .ThenInclude(e => e.Company)
                .Include(c => c.MergedIntoContact)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (contact == null)
                return NotFound();

            Contact = contact;

            // Historie aktivit tohoto kontaktu
            Activities = await _context.Activities
                .Where(a => a.ContactId == id)
                .Include(a => a.Company)
                .OrderByDescending(a => a.ActivityDate)
                .ToListAsync();

            // Historie úkolů tohoto kontaktu
            TaskItems = await _context.Tasks
                .Where(t => t.ContactId == id)
                .Include(t => t.Company)
                .OrderByDescending(t => t.DueDate)
                .ToListAsync();

            return Page();
        }
    }
}