using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Companies
{
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Company Company { get; set; } = new();

        public int ContactCount { get; set; }
        public int EmploymentCount { get; set; }
        public int ActivityCount { get; set; }
        public int TaskCount { get; set; }
        public int BranchCount { get; set; }
        public int MergedCompanyCount { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var result = await LoadCompanyAsync(id);

            if (!result)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var result = await LoadCompanyAsync(id);

            if (!result)
                return NotFound();

            Company.IsActive = false;
            Company.DeactivatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Firma byla úspěšně deaktivována. Všechna její data a historie zůstaly zachovány.";

            return RedirectToPage("./Index", new
            {
                ShowDeactivated = true
            });
        }

        private async Task<bool> LoadCompanyAsync(int id)
        {
            var company = await _context.Companies
                .FirstOrDefaultAsync(c =>
                    c.Id == id &&
                    !c.IsMerged &&
                    c.IsActive);

            if (company == null)
                return false;

            Company = company;

            ContactCount = await _context.Contacts
                .CountAsync(c => c.CompanyId == id);

            EmploymentCount = await _context.ContactEmployments
                .CountAsync(e => e.CompanyId == id);

            ActivityCount = await _context.Activities
                .CountAsync(a => a.CompanyId == id);

            TaskCount = await _context.Tasks
                .CountAsync(t => t.CompanyId == id);

            BranchCount = await _context.Companies
                .CountAsync(c => c.ParentCompanyId == id);

            MergedCompanyCount = await _context.Companies
                .CountAsync(c => c.MergedIntoCompanyId == id);

            return true;
        }
    }
}