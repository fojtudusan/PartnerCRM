
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;

namespace PartnerCRM.Pages.Tasks
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public CrmTask TaskItem { get; set; } = new();

        public SelectList CompaniesList { get; set; } = null!;
        public SelectList ContactsList { get; set; } = null!;
        public List<SelectListItem> ParentTasksList { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var task = await _context.Tasks
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
                return NotFound();

            TaskItem = task;

            await LoadListsAsync(selectPrimaryContact: true);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var existingTask = await _context.Tasks
                .FirstOrDefaultAsync(t => t.Id == TaskItem.Id);

            if (existingTask == null)
                return NotFound();

            CrmTask? parentTask = null;

            // Kontrola nadřazeného úkolu
            if (TaskItem.ParentTaskId.HasValue)
            {
                parentTask = await _context.Tasks
                    .FirstOrDefaultAsync(t =>
                        t.Id == TaskItem.ParentTaskId.Value &&
                        t.IsActive);

                bool existingInactiveParent =
                    TaskItem.ParentTaskId == existingTask.ParentTaskId &&
                    await _context.Tasks.AnyAsync(t =>
                        t.Id == TaskItem.ParentTaskId.Value &&
                        !t.IsActive);

                if (parentTask == null && !existingInactiveParent)
                {
                    ModelState.AddModelError(
                        "TaskItem.ParentTaskId",
                        "Vybraný nadřazený úkol neexistuje nebo je deaktivovaný.");
                }

                if (TaskItem.ParentTaskId == existingTask.Id)
                {
                    ModelState.AddModelError(
                        "TaskItem.ParentTaskId",
                        "Úkol nemůže být nadřazeným úkolem sám sobě.");
                }

                // Kontrola cyklické hierarchie
                var allTasks = await _context.Tasks
                    .Select(t => new
                    {
                        t.Id,
                        t.ParentTaskId
                    })
                    .ToListAsync();

                var descendantIds = new HashSet<int>();
                var pendingIds = new Queue<int>();

                pendingIds.Enqueue(existingTask.Id);

                while (pendingIds.Count > 0)
                {
                    int currentId = pendingIds.Dequeue();

                    var children = allTasks
                        .Where(t => t.ParentTaskId == currentId)
                        .Select(t => t.Id);

                    foreach (var childId in children)
                    {
                        if (descendantIds.Add(childId))
                            pendingIds.Enqueue(childId);
                    }
                }

                if (descendantIds.Contains(TaskItem.ParentTaskId.Value))
                {
                    ModelState.AddModelError(
                        "TaskItem.ParentTaskId",
                        "Úkol nemůže být nadřazeným úkolem některého ze svých podúkolů.");
                }

                if (parentTask != null &&
                    !ModelState.ContainsKey("TaskItem.ParentTaskId"))
                {
                    TaskItem.CompanyId = parentTask.CompanyId;
                    TaskItem.ContactId = parentTask.ContactId;
                }
            }

            // Kontrola firmy
            if (TaskItem.CompanyId.HasValue)
            {
                var companyExists = await _context.Companies
                    .AnyAsync(c =>
                        c.Id == TaskItem.CompanyId.Value &&
                        !c.IsMerged);

                if (!companyExists)
                {
                    ModelState.AddModelError(
                        "TaskItem.CompanyId",
                        "Vybraná firma neexistuje nebo je archivovaná.");
                }
            }

            // Kontrola kontaktní osoby
            if (TaskItem.ContactId.HasValue)
            {
                var employments = await _context.ContactEmployments
                    .Where(e =>
                        e.ContactId == TaskItem.ContactId.Value &&
                        e.IsCurrent &&
                        !e.Contact.IsMerged &&
                        e.Contact.IsActive &&
                        !e.Company.IsMerged)
                    .ToListAsync();

                if (!employments.Any())
                {
                    ModelState.AddModelError(
                        "TaskItem.ContactId",
                        "Kontakt nemá žádné aktivní působení ve firmě.");
                }
                else if (TaskItem.CompanyId.HasValue)
                {
                    var employmentExists = employments.Any(e =>
                        e.CompanyId == TaskItem.CompanyId.Value);

                    if (!employmentExists)
                    {
                        ModelState.AddModelError(
                            "TaskItem.ContactId",
                            "Kontakt v této firmě aktuálně nepůsobí.");
                    }
                }
                else if (employments.Count == 1)
                {
                    TaskItem.CompanyId = employments[0].CompanyId;
                }
                else
                {
                    ModelState.AddModelError(
                        "TaskItem.CompanyId",
                        "Kontakt působí ve více firmách. Vyberte firmu.");
                }
            }

            if (!ModelState.IsValid)
            {
                await LoadListsAsync();
                return Page();
            }

            existingTask.Title = TaskItem.Title;
            existingTask.ParentTaskId = TaskItem.ParentTaskId;
            existingTask.CompanyId = TaskItem.CompanyId;
            existingTask.ContactId = TaskItem.ContactId;
            existingTask.DueDate = TaskItem.DueDate;
            existingTask.Priority = TaskItem.Priority;
            existingTask.Status = TaskItem.Status;
            existingTask.Description = TaskItem.Description;

            // Pokud byl vybrán nový aktivní nadřazený úkol,
            // převezmeme také jeho zdrojovou aktivitu.
            if (parentTask != null)
            {
                existingTask.ActivityId = parentTask.ActivityId;
            }

            if (existingTask.Status == "Splněno")
            {
                existingTask.CompletedAt ??= DateTime.Now;
            }
            else
            {
                existingTask.CompletedAt = null;
            }

            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        private async Task LoadListsAsync(bool selectPrimaryContact = false)
        {
            CompaniesList = new SelectList(
                await _context.Companies
                    .Where(c => !c.IsMerged)
                    .OrderBy(c => c.Name)
                    .ToListAsync(),
                "Id",
                "Name",
                TaskItem.CompanyId);

            var contactsQuery = _context.ContactEmployments
                .Where(e =>
                    e.IsCurrent &&
                    !e.Contact.IsMerged &&
                    e.Contact.IsActive &&
                    !e.Company.IsMerged);

            if (TaskItem.CompanyId.HasValue)
            {
                contactsQuery = contactsQuery.Where(
                    e => e.CompanyId == TaskItem.CompanyId.Value);
            }

            var contacts = await contactsQuery
                .OrderByDescending(e => e.IsPrimary)
                .ThenBy(e => e.Contact.LastName)
                .ThenBy(e => e.Contact.FirstName)
                .Select(e => new
                {
                    e.ContactId,
                    Name = e.Contact.LastName + " " + e.Contact.FirstName,
                    e.IsPrimary
                })
                .ToListAsync();

            if (selectPrimaryContact &&
                !TaskItem.ContactId.HasValue &&
                TaskItem.CompanyId.HasValue)
            {
                TaskItem.ContactId = contacts
                    .Where(c => c.IsPrimary)
                    .Select(c => (int?)c.ContactId)
                    .FirstOrDefault();
            }

            ContactsList = new SelectList(
                contacts,
                "ContactId",
                "Name",
                TaskItem.ContactId);

            // Načtení podúkolů pro kontrolu cyklické hierarchie
            var allTasks = await _context.Tasks
                .Select(t => new
                {
                    t.Id,
                    t.ParentTaskId
                })
                .ToListAsync();

            var descendantIds = new HashSet<int>();
            var pendingIds = new Queue<int>();

            pendingIds.Enqueue(TaskItem.Id);

            while (pendingIds.Count > 0)
            {
                int currentId = pendingIds.Dequeue();

                var children = allTasks
                    .Where(t => t.ParentTaskId == currentId)
                    .Select(t => t.Id);

                foreach (var childId in children)
                {
                    if (descendantIds.Add(childId))
                        pendingIds.Enqueue(childId);
                }
            }

            var parentTasks = await _context.Tasks
                .Where(t =>
                    t.IsActive &&
                    t.Id != TaskItem.Id &&
                    !descendantIds.Contains(t.Id))
                .Include(t => t.Company)
                .OrderBy(t => t.Title)
                .Select(t => new
                {
                    t.Id,
                    Name = t.Title + " – " +
                        (t.Company != null ? t.Company.Name : "bez firmy")
                })
                .ToListAsync();

            ParentTasksList = parentTasks
                .Select(t => new SelectListItem
                {
                    Value = t.Id.ToString(),
                    Text = t.Name,
                    Selected = t.Id == TaskItem.ParentTaskId
                })
                .ToList();

            // Zachování již existující vazby na deaktivovaný úkol
            if (TaskItem.ParentTaskId.HasValue &&
                !ParentTasksList.Any(p =>
                    p.Value == TaskItem.ParentTaskId.Value.ToString()))
            {
                var inactiveParent = await _context.Tasks
                    .Include(t => t.Company)
                    .FirstOrDefaultAsync(t =>
                        t.Id == TaskItem.ParentTaskId.Value &&
                        !t.IsActive);

                if (inactiveParent != null)
                {
                    ParentTasksList.Insert(0, new SelectListItem
                    {
                        Value = inactiveParent.Id.ToString(),
                        Text = inactiveParent.Title +
                            " – " +
                            (inactiveParent.Company != null
                                ? inactiveParent.Company.Name
                                : "bez firmy") +
                            " (deaktivovaný – stávající vazba)",
                        Selected = true
                    });
                }
            }
        }

        public async Task<JsonResult> OnGetContactsAsync(int companyId)
        {
            var contacts = await _context.ContactEmployments
                .Where(e =>
                    e.CompanyId == companyId &&
                    e.IsCurrent &&
                    !e.Contact.IsMerged &&
                    e.Contact.IsActive &&
                    !e.Company.IsMerged)
                .OrderByDescending(e => e.IsPrimary)
                .ThenBy(e => e.Contact.LastName)
                .ThenBy(e => e.Contact.FirstName)
                .Select(e => new
                {
                    id = e.ContactId,
                    name = e.Contact.FirstName + " " + e.Contact.LastName,
                    isPrimary = e.IsPrimary
                })
                .ToListAsync();

            return new JsonResult(contacts);
        }
    }
}
