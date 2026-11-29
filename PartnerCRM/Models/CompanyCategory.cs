
using System.ComponentModel.DataAnnotations;

namespace PartnerCRM.Models
{
    public class CompanyCategory
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        // Aktivní / neaktivní kategorie
        public bool IsActive { get; set; } = true;
    }
}
