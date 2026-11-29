
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace PartnerCRM.Models
{
    public class EventAttachment
    {
        public int Id { get; set; }

        [Required]
        public int EventId { get; set; }

        [ValidateNever]
        public Event? Event { get; set; }

        [Required]
        [StringLength(255)]
        public string FileName { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string StoredFileName { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string FilePath { get; set; } = string.Empty;

        [StringLength(100)]
        public string? ContentType { get; set; }

        public long FileSize { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.Now;
    }
}
