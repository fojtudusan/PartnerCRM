
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Events
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Event> Events { get; set; }
            = new List<Event>();

        public List<string> Statuses { get; set; }
            = new List<string>();

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SelectedStatus { get; set; }

        public async Task OnGetAsync()
        {
            Statuses = await _context.Events
                .AsNoTracking()
                .Where(e => e.IsActive)
                .Select(e => e.Status)
                .Distinct()
                .OrderBy(s => s)
                .ToListAsync();

            var query = _context.Events
                .Where(e => e.IsActive)
                .Include(e => e.Leader)
                .Include(e => e.EventTypeLookup)
                .AsNoTracking()
                .AsQueryable();

            // Vyhledávání
            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                string search = SearchTerm.Trim();

                query = query.Where(e =>
                    e.Name.Contains(search) ||
                    (e.Location != null &&
                     e.Location.Contains(search)) ||
                    (e.Organizer != null &&
                     e.Organizer.Contains(search)));
            }

            // Filtrování podle stavu
            if (!string.IsNullOrWhiteSpace(SelectedStatus))
            {
                query = query.Where(e =>
                    e.Status == SelectedStatus);
            }

            // Seřazení podle začátku akce
            Events = await query
                .OrderBy(e => e.StartDate)
                .ToListAsync();
        }
    }
}
