
using System.ComponentModel.DataAnnotations;

namespace PartnerCRM.Models
{
    public class CompanyOperationType
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}
