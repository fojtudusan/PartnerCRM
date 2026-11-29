
using System.ComponentModel.DataAnnotations;

namespace PartnerCRM.Models
{
    public class CompanySource
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        // Aktivní / neaktivní zdroj
        public bool IsActive { get; set; } = true;
    }
}
