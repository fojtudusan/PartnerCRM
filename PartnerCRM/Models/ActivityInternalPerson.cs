
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace PartnerCRM.Models
{
    public class ActivityInternalPerson
    {
        public int Id { get; set; }

        [Required]
        public int ActivityId { get; set; }

        [Required]
        public int InternalPersonId { get; set; }

        [ValidateNever]
        public Activity Activity { get; set; } = null!;

        [ValidateNever]
        public InternalPerson InternalPerson { get; set; } = null!;
    }
}
