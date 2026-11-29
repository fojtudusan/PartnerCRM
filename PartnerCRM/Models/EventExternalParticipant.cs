
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace PartnerCRM.Models
{
    public class EventExternalParticipant
    {
        public int Id { get; set; }

        [Required]
        public int EventId { get; set; }

        [ValidateNever]
        public Event? Event { get; set; }

        [Required]
        public int ContactId { get; set; }

        [ValidateNever]
        public Contact? Contact { get; set; }

        [StringLength(200)]
        public string? Role { get; set; }
    }
}
