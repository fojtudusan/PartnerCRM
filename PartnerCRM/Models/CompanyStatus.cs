
using System.ComponentModel.DataAnnotations;

namespace PartnerCRM.Models
{
    public class CompanyStatus
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        // Aktivní / neaktivní stav
        public bool IsActive { get; set; } = true;
    }
}
