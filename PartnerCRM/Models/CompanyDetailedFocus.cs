
using System.ComponentModel.DataAnnotations;

namespace PartnerCRM.Models
{
    public class CompanyDetailedFocus
    {
        public int Id { get; set; }

        [Required]
        [StringLength(500)]
        public string Name { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}
