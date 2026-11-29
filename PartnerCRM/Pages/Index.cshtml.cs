
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // Souhrnné statistiky
        public int CompaniesCount { get; set; }
        public int ContactsCount { get; set; }
        public int ActivitiesCount { get; set; }
        public int EventsCount { get; set; }
        public int OpenTasksCount { get; set; }
        public int OverdueTasksCount { get; set; }

        // Seznamy pro dashboard
        public IList<CrmTask> UpcomingTasks { get; set; }
            = new List<CrmTask>();

        public IList<Activity> RecentActivities { get; set; }
            = new List<Activity>();

        public async Task OnGetAsync()
        {
            var today = DateTime.Today;

            // Aktivní firmy bez sloučených záznamů
            CompaniesCount = await _context.Companies
                .CountAsync(c =>
                    c.IsActive &&
                    !c.IsMerged);

            // Aktivní kontakty bez sloučených záznamů
            ContactsCount = await _context.Contacts
                .CountAsync(c =>
                    c.IsActive &&
                    !c.IsMerged);

            // Aktivní aktivity u aktivních firem
            ActivitiesCount = await _context.Activities
                .CountAsync(a =>
                    a.IsActive &&
                    a.Company.IsActive &&
                    !a.Company.IsMerged);

            // Aktivní akce
            EventsCount = await _context.Events
                .CountAsync(e => e.IsActive);

            // Otevřené úkoly u aktivních firem
            OpenTasksCount = await _context.Tasks
                .CountAsync(t =>
                    t.Status != "Splněno" &&
                    t.Status != "Zrušeno" &&
                    t.Company != null &&
                    t.Company.IsActive &&
                    !t.Company.IsMerged);

            // Úkoly po termínu
            OverdueTasksCount = await _context.Tasks
                .CountAsync(t =>
                    t.Status != "Splněno" &&
                    t.Status != "Zrušeno" &&
                    t.DueDate < today &&
                    t.Company != null &&
                    t.Company.IsActive &&
                    !t.Company.IsMerged);

            // Nejbližší otevřené úkoly
            UpcomingTasks = await _context.Tasks
                .Include(t => t.Company)
                .Where(t =>
                    t.Status != "Splněno" &&
                    t.Status != "Zrušeno" &&
                    t.Company != null &&
                    t.Company.IsActive &&
                    !t.Company.IsMerged)
                .OrderBy(t => t.DueDate)
                .Take(5)
                .ToListAsync();

            // Poslední aktivní aktivity
            RecentActivities = await _context.Activities
                .Include(a => a.Company)
                .Where(a =>
                    a.IsActive &&
                    a.Company.IsActive &&
                    !a.Company.IsMerged)
                .OrderByDescending(a => a.ActivityDate)
                .Take(5)
                .ToListAsync();
        }
    }
}
