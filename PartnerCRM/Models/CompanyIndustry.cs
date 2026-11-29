
using System.ComponentModel.DataAnnotations;

namespace PartnerCRM.Models
{
    public class CompanyIndustry
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        // Aktivní / neaktivní obor
        public bool IsActive { get; set; } = true;
    }
}
