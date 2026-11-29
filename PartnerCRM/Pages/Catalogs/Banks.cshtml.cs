
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Data;
using PartnerCRM.Models;
using System.Globalization;

namespace PartnerCRM.Pages.Catalogs
{
    public class BanksModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public BanksModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Bank> Banks { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty]
        public string NewName { get; set; } = string.Empty;

        [BindProperty]
        public string NewBankCode { get; set; } = string.Empty;

        public async Task OnGetAsync()
        {
            await LoadBanksAsync();
        }

        private async Task LoadBanksAsync()
        {
            var banks = await _context.Banks
                .AsNoTracking()
                .OrderBy(b => b.BankCode)
                .ToListAsync();

            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                string search = SearchTerm.Trim();

                banks = banks.Where(b =>
                    b.Name.Contains(
                        search,
                        StringComparison.CurrentCultureIgnoreCase) ||
                    b.BankCode.Contains(
                        search,
                        StringComparison.CurrentCultureIgnoreCase))
                    .ToList();
            }

            Banks = banks;
        }

        private bool ValidateBank(string name, string bankCode)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] = "Vyplňte název banky.";
                return false;
            }

            if (name.Length > 150)
            {
                TempData["Error"] = "Název banky může mít maximálně 150 znaků.";
                return false;
            }

            if (bankCode.Length != 4 ||
                !bankCode.All(c => c >= '0' && c <= '9'))
            {
                TempData["Error"] =
                    "Bankovní kód musí obsahovat přesně 4 číslice.";

                return false;
            }

            return true;
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            NewName = NewName?.Trim() ?? string.Empty;
            NewBankCode = NewBankCode?.Trim() ?? string.Empty;

            if (!ValidateBank(NewName, NewBankCode))
                return RedirectToPage();

            bool codeExists = await _context.Banks
                .AnyAsync(b => b.BankCode == NewBankCode);

            if (codeExists)
            {
                TempData["Error"] =
                    $"Bankovní kód {NewBankCode} již existuje.";

                return RedirectToPage();
            }

            var bank = new Bank
            {
                Name = NewName,
                BankCode = NewBankCode,
                IsActive = true
            };

            _context.Banks.Add(bank);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "Banku se nepodařilo uložit. Zkontrolujte, zda již bankovní kód neexistuje.";

                return RedirectToPage();
            }

            TempData["Success"] = "Banka byla úspěšně přidána.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync(
            int id,
            string name,
            string bankCode)
        {
            name = name?.Trim() ?? string.Empty;
            bankCode = bankCode?.Trim() ?? string.Empty;

            if (!ValidateBank(name, bankCode))
                return RedirectToPage();

            var bank = await _context.Banks
                .FirstOrDefaultAsync(b => b.Id == id);

            if (bank == null)
                return NotFound();

            bool codeExists = await _context.Banks
                .AnyAsync(b =>
                    b.BankCode == bankCode &&
                    b.Id != id);

            if (codeExists)
            {
                TempData["Error"] =
                    $"Bankovní kód {bankCode} již používá jiná banka.";

                return RedirectToPage();
            }

            bank.Name = name;
            bank.BankCode = bankCode;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "Změny se nepodařilo uložit. Bankovní kód již může být používán.";

                return RedirectToPage();
            }

            TempData["Success"] = "Údaje banky byly upraveny.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleActiveAsync(int id)
        {
            var bank = await _context.Banks
                .FirstOrDefaultAsync(b => b.Id == id);

            if (bank == null)
                return NotFound();

            bank.IsActive = !bank.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = bank.IsActive
                ? "Banka byla aktivována."
                : "Banka byla deaktivována.";

            return RedirectToPage();
        }
    }
}
