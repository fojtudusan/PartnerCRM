
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace PartnerCRM.Models
{
    public class ActivityContactParticipant
    {
        public int Id { get; set; }

        [Required]
        public int ActivityId { get; set; }

        [Required]
        public int ContactId { get; set; }

        [ValidateNever]
        public Activity Activity { get; set; } = null!;

        [ValidateNever]
        public Contact Contact { get; set; } = null!;
    }
}
