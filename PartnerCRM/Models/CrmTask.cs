
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace PartnerCRM.Models
{
    public class CrmTask
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        public int? CompanyId { get; set; }

        public int? ContactId { get; set; }

        // Zdrojová aktivita
        public int? ActivityId { get; set; }

        [ValidateNever]
        public Activity? Activity { get; set; }

        // Marketingová kampaň
        public int? MarketingCampaignId { get; set; }

        [ValidateNever]
        public MarketingCampaign? MarketingCampaign { get; set; }

        // Související akce
        public int? EventId { get; set; }

        [ValidateNever]
        public Event? Event { get; set; }

        // Nadřazený úkol
        public int? ParentTaskId { get; set; }

        [ValidateNever]
        public CrmTask? ParentTask { get; set; }

        // Podřízené úkoly
        [ValidateNever]
        public ICollection<CrmTask> ChildTasks { get; set; }
            = new List<CrmTask>();

        // Související aktivity
        [ValidateNever]
        public ICollection<Activity> Activities { get; set; }
            = new List<Activity>();

        [Required]
        public DateTime DueDate { get; set; }
            = DateTime.Now.AddDays(1);

        [Required]
        [StringLength(20)]
        public string Priority { get; set; } = "Normální";

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Nový";

        // Číselník stavů úkolů
        public int? CrmTaskStatusId { get; set; }

        [ValidateNever]
        public CrmTaskStatus? CrmTaskStatus { get; set; }

        [StringLength(3000)]
        public string? Description { get; set; }

        public DateTime? CompletedAt { get; set; }

        public bool IsActive { get; set; } = true;

        [ValidateNever]
        public Company? Company { get; set; }

        [ValidateNever]
        public Contact? Contact { get; set; }
    }
}
