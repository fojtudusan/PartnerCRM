
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Contacts
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public CreateModel(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [BindProperty]
        public Contact Contact { get; set; } = new();

        [BindProperty]
        public bool IsPrimary { get; set; }

        [BindProperty]
        public IFormFile? ContactPhoto { get; set; }

        [BindProperty]
        public bool ConfirmEmailDuplicate { get; set; }

        public bool EmailDuplicateWarning { get; set; }

        public ContactMatch? EmailMatch { get; set; }

        public class ContactMatch
        {
            public int Id { get; set; }
            public string FirstName { get; set; } = "";
            public string LastName { get; set; } = "";
            public string? Email { get; set; }
            public string? Position { get; set; }
            public string CompanyName { get; set; } = "";
        }

        public SelectList CompaniesList { get; set; } = null!;

        public SelectList PositionsList { get; set; } = null!;

        public async Task OnGetAsync(int? companyId)
        {
            await LoadCompaniesAsync();
            await LoadContactPositionsAsync();

            if (companyId.HasValue)
            {
                var companyExists = await _context.Companies
                    .AnyAsync(c =>
                        c.Id == companyId.Value &&
                        c.IsActive &&
                        !c.IsMerged);

                if (companyExists)
                    Contact.CompanyId = companyId.Value;
            }
        }

        // =====================================
        // PRŮBĚŽNÉ VYHLEDÁVÁNÍ KONTAKTŮ
        // =====================================

        public async Task<JsonResult> OnGetSearchContactsAsync(
            string? firstName,
            string? lastName,
            string? email)
        {
            var query = _context.Contacts
                .AsNoTracking()
                .Include(c => c.Company)
                .Where(c =>
                    !c.IsMerged &&
                    !c.Company.IsMerged)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(email))
            {
                var searchEmail = email.Trim().ToLower();

                if (searchEmail.Length < 3)
                    return new JsonResult(new List<object>());

                query = query.Where(c =>
                    c.Email != null &&
                    c.Email.ToLower().Contains(searchEmail));
            }
            else
            {
                firstName = firstName?.Trim();
                lastName = lastName?.Trim();

                if (string.IsNullOrWhiteSpace(firstName) &&
                    string.IsNullOrWhiteSpace(lastName))
                {
                    return new JsonResult(new List<object>());
                }

                if (!string.IsNullOrWhiteSpace(firstName) &&
                    !string.IsNullOrWhiteSpace(lastName))
                {
                    var first = firstName.ToUpper();
                    var last = lastName.ToUpper();

                    query = query.Where(c =>
                        c.FirstName.ToUpper().Contains(first) &&
                        c.LastName.ToUpper().Contains(last));
                }
                else if (!string.IsNullOrWhiteSpace(firstName))
                {
                    if (firstName.Length < 2)
                        return new JsonResult(new List<object>());

                    var first = firstName.ToUpper();

                    query = query.Where(c =>
                        c.FirstName.ToUpper().Contains(first));
                }
                else
                {
                    if (lastName!.Length < 2)
                        return new JsonResult(new List<object>());

                    var last = lastName.ToUpper();

                    query = query.Where(c =>
                        c.LastName.ToUpper().Contains(last));
                }
            }

            var contacts = await query
                .OrderBy(c => c.LastName)
                .ThenBy(c => c.FirstName)
                .Take(10)
                .Select(c => new ContactMatch
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    Email = c.Email,
                    Position = c.Position,
                    CompanyName = c.Company.Name
                })
                .ToListAsync();

            var results = contacts.Select(c => new
            {
                id = c.Id,
                firstName = c.FirstName,
                lastName = c.LastName,
                email = c.Email,
                position = c.Position,
                companyName = c.CompanyName,
                editUrl = Url.Page(
                    "./Edit",
                    new { id = c.Id })
            });

            return new JsonResult(results);
        }

        // =====================================
        // ULOŽENÍ NOVÉHO KONTAKTU
        // =====================================

        public async Task<IActionResult> OnPostAsync()
        {
            // Kontrola existence aktivní firmy
            var companyExists = await _context.Companies
                .AnyAsync(c =>
                    c.Id == Contact.CompanyId &&
                    c.IsActive &&
                    !c.IsMerged);

            if (!companyExists)
            {
                ModelState.AddModelError(
                    "Contact.CompanyId",
                    "Vyberte platnou aktivní firmu.");
            }

            // Kontrola, zda je vybraná pracovní pozice aktivní
            if (!string.IsNullOrWhiteSpace(Contact.Position))
            {
                var positionExists = await _context.ContactPositions
                    .AnyAsync(p =>
                        p.Name == Contact.Position &&
                        p.IsActive);

                if (!positionExists)
                {
                    ModelState.AddModelError(
                        "Contact.Position",
                        "Vyberte platnou pracovní pozici z číselníku.");
                }
            }

            // Kontrola duplicitního e-mailu
            if (!string.IsNullOrWhiteSpace(Contact.Email))
            {
                var normalizedEmail = Contact.Email.Trim().ToLower();

                EmailMatch = await _context.Contacts
                    .AsNoTracking()
                    .Where(c =>
                        !c.IsMerged &&
                        !c.Company.IsMerged &&
                        c.Email != null &&
                        c.Email.Trim().ToLower() == normalizedEmail)
                    .Select(c => new ContactMatch
                    {
                        Id = c.Id,
                        FirstName = c.FirstName,
                        LastName = c.LastName,
                        Email = c.Email,
                        Position = c.Position,
                        CompanyName = c.Company.Name
                    })
                    .FirstOrDefaultAsync();

                EmailDuplicateWarning = EmailMatch != null;
            }

            // Kontrola formuláře a potvrzení duplicity
            if (!ModelState.IsValid ||
                (EmailDuplicateWarning && !ConfirmEmailDuplicate))
            {
                await LoadCompaniesAsync();
                await LoadContactPositionsAsync();
                return Page();
            }

            // Uložení fotografie kontaktu
            if (ContactPhoto != null && ContactPhoto.Length > 0)
            {
                var extension = Path.GetExtension(ContactPhoto.FileName)
                    .ToLowerInvariant();

                var allowedExtensions = new[]
                {
                    ".jpg", ".jpeg", ".png", ".webp"
                };

                if (!allowedExtensions.Contains(extension) ||
                    ContactPhoto.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError(
                        nameof(ContactPhoto),
                        "Fotografie musí být JPG, PNG nebo WEBP a maximálně 5 MB.");

                    await LoadCompaniesAsync();
                    await LoadContactPositionsAsync();
                    return Page();
                }

                var uploadsFolder = Path.Combine(
                    _environment.WebRootPath,
                    "uploads",
                    "contacts");

                Directory.CreateDirectory(uploadsFolder);

                var fileName = $"{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ContactPhoto.CopyToAsync(stream);
                }

                Contact.PhotoPath = $"/uploads/contacts/{fileName}";
            }

            // Vytvoření prvního aktivního působení
            var employment = new ContactEmployment
            {
                Contact = Contact,
                CompanyId = Contact.CompanyId,
                Position = Contact.Position,
                DateFrom = DateTime.Today,
                IsCurrent = true,
                IsPrimary = IsPrimary
            };

            Contact.Employments.Add(employment);

            // Kontakt i jeho první působení uloží EF společně
            _context.Contacts.Add(Contact);

            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        // =====================================
        // NAČTENÍ AKTIVNÍCH FIREM
        // =====================================

        private async Task LoadCompaniesAsync()
        {
            var companies = await _context.Companies
                .Where(c => c.IsActive && !c.IsMerged)
                .OrderBy(c => c.Name)
                .ToListAsync();

            CompaniesList = new SelectList(
                companies,
                "Id",
                "Name",
                Contact.CompanyId);
        }

        // =====================================
        // NAČTENÍ PRACOVNÍCH POZIC
        // =====================================

        private async Task LoadContactPositionsAsync()
        {
            var positions = await _context.ContactPositions
                .Where(p => p.IsActive)
                .OrderBy(p => p.Name)
                .ToListAsync();

            PositionsList = new SelectList(
                positions,
                "Name",
                "Name",
                Contact.Position);
        }
    }
}
