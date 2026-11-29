using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Companies
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Company> Companies { get; set; }
            = new List<Company>();

        public IList<CompanyType> CompanyTypes { get; set; }
            = new List<CompanyType>();

        public Dictionary<int, DateTime?> LastActivityDates { get; set; }
            = new Dictionary<int, DateTime?>();

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty(SupportsGet = true)]
        public List<int> SelectedCompanyTypeIds { get; set; }
            = new List<int>();

        [BindProperty(SupportsGet = true)]
        public bool ShowArchived { get; set; }

        [BindProperty(SupportsGet = true)]
        public bool ShowDeactivated { get; set; }

        public async Task OnGetAsync()
        {
            var query = _context.Companies
                .AsQueryable();

            // Rozlišení aktivních, deaktivovaných a sloučených firem
            if (ShowArchived)
            {
                query = query.Where(c => c.IsMerged);
            }
            else if (ShowDeactivated)
            {
                query = query.Where(c =>
                    !c.IsMerged && !c.IsActive);
            }
            else
            {
                query = query.Where(c =>
                    !c.IsMerged && c.IsActive);
            }

            // Vyhledávání podle názvu firmy nebo kontaktní osoby
            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                var search = SearchTerm.Trim();
                var searchUpper = search.ToUpper();

                query = query.Where(c =>
                    c.Name.ToUpper().Contains(searchUpper) ||
                    c.Contacts.Any(contact =>
                        (contact.FirstName + " " +
                         contact.LastName).ToUpper().Contains(searchUpper) ||
                        (contact.LastName + " " +
                         contact.FirstName).ToUpper().Contains(searchUpper) ||
                        contact.FirstName.ToUpper().Contains(searchUpper) ||
                        contact.LastName.ToUpper().Contains(searchUpper)
                    )
                );
            }

            // Filtrování podle více typů firmy (OR)
            if (SelectedCompanyTypeIds.Any())
            {
                query = query.Where(c =>
                    c.CompanyTypes.Any(t =>
                        SelectedCompanyTypeIds.Contains(t.Id)));
            }

            Companies = await query
                .Include(c => c.CompanyTypes)
                .Include(c => c.CompanyCategory)
                .Include(c => c.CompanyStatus)
                .Include(c => c.City)
                .OrderBy(c => c.Name)
                .ToListAsync();

            // Načtení poslední aktivity pro zobrazené firmy
            var companyIds = Companies
                .Select(c => c.Id)
                .ToList();

            var lastActivities = await _context.Activities
                .Where(a => companyIds.Contains(a.CompanyId))
                .GroupBy(a => a.CompanyId)
                .Select(g => new
                {
                    CompanyId = g.Key,
                    LastActivityDate = g.Max(a => a.ActivityDate)
                })
                .ToListAsync();

            LastActivityDates = lastActivities.ToDictionary(
                x => x.CompanyId,
                x => (DateTime?)x.LastActivityDate);

            CompanyTypes = await _context.CompanyTypes
                .OrderBy(t => t.Name)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostActivateAsync(int id)
        {
            var company = await _context.Companies
                .FirstOrDefaultAsync(c =>
                    c.Id == id &&
                    !c.IsMerged &&
                    !c.IsActive);

            if (company == null)
                return NotFound();

            company.IsActive = true;
            company.DeactivatedAt = null;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Firma byla úspěšně znovu aktivována.";

            return RedirectToPage("./Index");
        }
    }
}