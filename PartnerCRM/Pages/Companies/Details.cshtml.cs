
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Companies
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public DetailsModel(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public Company Company { get; set; } = null!;
        public string? ParentCompanyName { get; set; }
        public string? CompanySourceName { get; set; }
        public string? CompanyCategoryName { get; set; }
        public string? CompanyStatusName { get; set; }
        public string? CompanyIndustryName { get; set; }
        public string? CompanyDetailedFocusName { get; set; }
        public string? CompanyOperationTypeName { get; set; }

        public IList<ContactEmployment> Employments { get; set; }
            = new List<ContactEmployment>();

        public IList<Activity> Activities { get; set; }
            = new List<Activity>();

        public IList<CrmTask> TaskItems { get; set; }
            = new List<CrmTask>();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var company = await _context.Companies
                .Include(c => c.CompanyTypes)
                .Include(c => c.City)
                .Include(c => c.Country)
                .Include(c => c.Bank)
                .Include(c => c.MergedIntoCompany)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (company == null)
                return NotFound();

            Company = company;

            if (company.ParentCompanyId.HasValue)
            {
                ParentCompanyName = await _context.Companies
                    .Where(c => c.Id == company.ParentCompanyId.Value)
                    .Select(c => c.Name)
                    .FirstOrDefaultAsync();
            }

            if (company.CompanySourceId.HasValue)
                CompanySourceName = await _context.CompanySources
                    .Where(x => x.Id == company.CompanySourceId.Value)
                    .Select(x => x.Name).FirstOrDefaultAsync();

            if (company.CompanyCategoryId.HasValue)
                CompanyCategoryName = await _context.CompanyCategories
                    .Where(x => x.Id == company.CompanyCategoryId.Value)
                    .Select(x => x.Name).FirstOrDefaultAsync();

            if (company.CompanyStatusId.HasValue)
                CompanyStatusName = await _context.CompanyStatuses
                    .Where(x => x.Id == company.CompanyStatusId.Value)
                    .Select(x => x.Name).FirstOrDefaultAsync();

            if (company.CompanyIndustryId.HasValue)
                CompanyIndustryName = await _context.CompanyIndustries
                    .Where(x => x.Id == company.CompanyIndustryId.Value)
                    .Select(x => x.Name).FirstOrDefaultAsync();

            if (company.CompanyDetailedFocusId.HasValue)
                CompanyDetailedFocusName = await _context.CompanyDetailedFocuses
                    .Where(x => x.Id == company.CompanyDetailedFocusId.Value)
                    .Select(x => x.Name).FirstOrDefaultAsync();

            if (company.CompanyOperationTypeId.HasValue)
                CompanyOperationTypeName = await _context.CompanyOperationTypes
                    .Where(x => x.Id == company.CompanyOperationTypeId.Value)
                    .Select(x => x.Name).FirstOrDefaultAsync();

            // Aktivní kontakty působící v této firmě
            Employments = await _context.ContactEmployments
                .Where(e =>
                    e.CompanyId == id &&
                    e.IsCurrent &&
                    !e.Contact.IsMerged)
                .Include(e => e.Contact)
                .OrderBy(e => e.Contact.LastName)
                .ThenBy(e => e.Contact.FirstName)
                .ToListAsync();

            // Historie aktivit firmy
            Activities = await _context.Activities
                .Where(a => a.CompanyId == id)
                .Include(a => a.Contact)
                .OrderByDescending(a => a.ActivityDate)
                .ToListAsync();

            // Historie úkolů firmy
            TaskItems = await _context.Tasks
                .Where(t => t.CompanyId == id)
                .Include(t => t.Contact)
                .OrderByDescending(t => t.DueDate)
                .ToListAsync();

            return Page();
        }

        // NDA je uložen mimo wwwroot a lze jej stáhnout pouze přes tento handler.
        public async Task<IActionResult> OnGetDownloadNdaAsync(int id)
        {
            if (User?.Identity?.IsAuthenticated != true)
                return Challenge();

            var fileName = await _context.Companies
                .Where(c => c.Id == id)
                .Select(c => c.NdaDocumentPath)
                .FirstOrDefaultAsync();

            if (string.IsNullOrWhiteSpace(fileName))
                return NotFound();

            // V databázi smí být pouze název souboru, nikoli cesta.
            if (!string.Equals(fileName, Path.GetFileName(fileName), StringComparison.Ordinal))
                return NotFound();

            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            if (extension is not (".pdf" or ".doc" or ".docx"))
                return NotFound();

            var directory = Path.Combine(
                _environment.ContentRootPath,
                "App_Data",
                "NdaDocuments");
            var fullPath = Path.GetFullPath(Path.Combine(directory, fileName));
            var fullDirectory = Path.GetFullPath(directory) + Path.DirectorySeparatorChar;

            if (!fullPath.StartsWith(fullDirectory, StringComparison.OrdinalIgnoreCase) ||
                !System.IO.File.Exists(fullPath))
                return NotFound();

            var contentType = extension switch
            {
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                _ => "application/octet-stream"
            };

            return PhysicalFile(fullPath, contentType, fileName);
        }
    }
}
