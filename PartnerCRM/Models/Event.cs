
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace PartnerCRM.Models
{
    public class Event
    {
        public int Id { get; set; }

        public bool IsActive { get; set; } = true;

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        // Povinná vazba na číselník typů akcí
        [Range(1, int.MaxValue, ErrorMessage = "Vyberte typ akce.")]
        public int EventTypeId { get; set; }

        [ValidateNever]
        public EventType? EventTypeLookup { get; set; }

        // Termín akce
        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        // Místo konání
        [StringLength(200)]
        public string? Location { get; set; }

        [StringLength(300)]
        public string? Address { get; set; }

        // Organizátor
        [StringLength(200)]
        public string? Organizer { get; set; }

        // Odpovědná osoba
        [Required]
        public int LeaderId { get; set; }

        [ValidateNever]
        public InternalPerson? Leader { get; set; }

        // Stav akce
        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Plánovaná";

        // Popis a poznámky
        [StringLength(5000)]
        public string? Description { get; set; }

        // Vazba na marketingovou kampaň
        public int? MarketingCampaignId { get; set; }

        [ValidateNever]
        public MarketingCampaign? MarketingCampaign { get; set; }

        // Interní účastníci GEORGE
        [ValidateNever]
        public ICollection<EventParticipant> Participants { get; set; }
            = new List<EventParticipant>();

        // Externí účastníci – kontakty jiných společností
        [ValidateNever]
        public ICollection<EventExternalParticipant> ExternalParticipants { get; set; }
            = new List<EventExternalParticipant>();

        // Dokumenty
        [ValidateNever]
        public ICollection<EventAttachment> Attachments { get; set; }
            = new List<EventAttachment>();

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
