
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using PartnerCRM.Models;

namespace PartnerCRM.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Company> Companies { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Activity> Activities { get; set; }
        public DbSet<ActivityAttachment> ActivityAttachments { get; set; }
        public DbSet<CrmTask> Tasks { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<Bank> Banks { get; set; }
        public DbSet<CompanyType> CompanyTypes { get; set; }
        public DbSet<ContactEmployment> ContactEmployments { get; set; }
        public DbSet<ContactPosition> ContactPositions { get; set; }
        public DbSet<ProductType> ProductTypes { get; set; }
        public DbSet<ProductionArea> ProductionAreas { get; set; }
        public DbSet<EmailTemplate> EmailTemplates { get; set; }
        public DbSet<MarketingCampaign> MarketingCampaigns { get; set; }
        public DbSet<MarketingRecipient> MarketingRecipients { get; set; }
        public DbSet<UserInvitation> UserInvitations { get; set; }
        public DbSet<CompanyCategory> CompanyCategories { get; set; }
        public DbSet<CompanyStatus> CompanyStatuses { get; set; }
        public DbSet<CompanyIndustry> CompanyIndustries { get; set; }
        public DbSet<CompanyOperationType> CompanyOperationTypes { get; set; }
        public DbSet<CompanyDetailedFocus> CompanyDetailedFocuses { get; set; }
        public DbSet<CompanySource> CompanySources { get; set; }
        public DbSet<ActivityType> ActivityTypes { get; set; }
        public DbSet<CrmTaskStatus> CrmTaskStatuses { get; set; }
        public DbSet<MarketingCampaignStatus> MarketingCampaignStatuses { get; set; }

        // Interní osoby GEORGE
        public DbSet<InternalPerson> InternalPersons { get; set; }
        // Účastníci aktivit
        public DbSet<ActivityInternalPerson> ActivityInternalPersons { get; set; }
        public DbSet<ActivityContactParticipant> ActivityContactParticipants { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<EventParticipant> EventParticipants { get; set; }
        public DbSet<EventExternalParticipant> EventExternalParticipants { get; set; }
        public DbSet<EventAttachment> EventAttachments { get; set; }
        public DbSet<EventType> EventTypes { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Unikátní kód banky
            modelBuilder.Entity<Bank>()
                .HasIndex(b => b.BankCode)
                .IsUnique();

            // Organizační struktura firem
            modelBuilder.Entity<Company>()
                .HasOne(c => c.ParentCompany)
                .WithMany(c => c.Branches)
                .HasForeignKey(c => c.ParentCompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Evidence sloučení firem
            modelBuilder.Entity<Company>()
                .HasOne(c => c.MergedIntoCompany)
                .WithMany(c => c.MergedCompanies)
                .HasForeignKey(c => c.MergedIntoCompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Evidence sloučení kontaktů
            modelBuilder.Entity<Contact>()
                .HasOne(c => c.MergedIntoContact)
                .WithMany(c => c.MergedContacts)
                .HasForeignKey(c => c.MergedIntoContactId)
                .OnDelete(DeleteBehavior.Restrict);

            // Historie působení kontaktů ve firmách
            modelBuilder.Entity<ContactEmployment>()
                .HasOne(e => e.Contact)
                .WithMany(c => c.Employments)
                .HasForeignKey(e => e.ContactId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ContactEmployment>()
                .HasOne(e => e.Company)
                .WithMany(c => c.ContactEmployments)
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Pracovní pozice kontaktů
            modelBuilder.Entity<ContactEmployment>()
                .HasOne(e => e.PositionLookup)
                .WithMany()
                .HasForeignKey(e => e.ContactPositionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Nejvýše jeden aktivní hlavní kontakt pro každou firmu
            modelBuilder.Entity<ContactEmployment>()
                .HasIndex(e => e.CompanyId)
                .IsUnique()
                .HasFilter("\"IsPrimary\" = 1 AND \"IsCurrent\" = 1");

            // Hierarchie oblastí produkce
            modelBuilder.Entity<ProductionArea>()
                .HasOne(p => p.ParentProductionArea)
                .WithMany(p => p.SubAreas)
                .HasForeignKey(p => p.ParentProductionAreaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Hierarchie aktivit
            modelBuilder.Entity<Activity>()
                .HasOne(a => a.ParentActivity)
                .WithMany(a => a.ChildActivities)
                .HasForeignKey(a => a.ParentActivityId)
                .OnDelete(DeleteBehavior.Restrict);

            // Číselník typů aktivit
            modelBuilder.Entity<Activity>()
                .HasOne(a => a.ActivityType)
                .WithMany()
                .HasForeignKey(a => a.ActivityTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Přílohy aktivit
            modelBuilder.Entity<ActivityAttachment>()
                .HasOne(a => a.Activity)
                .WithMany(a => a.Attachments)
                .HasForeignKey(a => a.ActivityId)
                .OnDelete(DeleteBehavior.Cascade);

            // Číselník stavů marketingových kampaní
            modelBuilder.Entity<MarketingCampaign>()
                .HasOne(c => c.MarketingCampaignStatus)
                .WithMany()
                .HasForeignKey(c => c.MarketingCampaignStatusId)
                .OnDelete(DeleteBehavior.Restrict);

            // Vazba úkolu na aktivitu
            modelBuilder.Entity<CrmTask>()
                .HasOne(t => t.Activity)
                .WithMany()
                .HasForeignKey(t => t.ActivityId)
                .OnDelete(DeleteBehavior.SetNull);

            // Hierarchie úkolů
            modelBuilder.Entity<CrmTask>()
                .HasOne(t => t.ParentTask)
                .WithMany(t => t.ChildTasks)
                .HasForeignKey(t => t.ParentTaskId)
                .OnDelete(DeleteBehavior.Restrict);

            // Číselník stavů úkolů
            modelBuilder.Entity<CrmTask>()
                .HasOne(t => t.CrmTaskStatus)
                .WithMany()
                .HasForeignKey(t => t.CrmTaskStatusId)
                .OnDelete(DeleteBehavior.Restrict);

            // Vazba aktivity na související úkol
            modelBuilder.Entity<Activity>()
                .HasOne(a => a.Task)
                .WithMany(t => t.Activities)
                .HasForeignKey(a => a.TaskId)
                .OnDelete(DeleteBehavior.SetNull);

            // Unikátní zkratka typu zboží
            modelBuilder.Entity<ProductType>()
                .HasIndex(p => p.Code)
                .IsUnique();

            // Marketingová akce – e-mailová šablona
            modelBuilder.Entity<MarketingCampaign>()
                .HasOne(c => c.EmailTemplate)
                .WithMany()
                .HasForeignKey(c => c.EmailTemplateId)
                .OnDelete(DeleteBehavior.Restrict);

            // Příjemci marketingové akce
            modelBuilder.Entity<MarketingRecipient>()
                .HasOne(r => r.MarketingCampaign)
                .WithMany(c => c.Recipients)
                .HasForeignKey(r => r.MarketingCampaignId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MarketingRecipient>()
                .HasOne(r => r.Company)
                .WithMany()
                .HasForeignKey(r => r.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MarketingRecipient>()
                .HasOne(r => r.Contact)
                .WithMany()
                .HasForeignKey(r => r.ContactId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MarketingRecipient>()
                .HasIndex(r => new { r.MarketingCampaignId, r.EmailAddress })
                .IsUnique();

            // Marketingová kampaň – související aktivity
            modelBuilder.Entity<Activity>()
                .HasOne(a => a.MarketingCampaign)
                .WithMany(c => c.Activities)
                .HasForeignKey(a => a.MarketingCampaignId)
                .OnDelete(DeleteBehavior.SetNull);

            // Interní účastníci aktivit GEORGE
            modelBuilder.Entity<ActivityInternalPerson>()
                .HasOne(p => p.Activity)
                .WithMany(a => a.InternalParticipants)
                .HasForeignKey(p => p.ActivityId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ActivityInternalPerson>()
                .HasOne(p => p.InternalPerson)
                .WithMany()
                .HasForeignKey(p => p.InternalPersonId)
                .OnDelete(DeleteBehavior.Restrict);

            // Jeden interní účastník může být u aktivity uveden pouze jednou
            modelBuilder.Entity<ActivityInternalPerson>()
                .HasIndex(p => new { p.ActivityId, p.InternalPersonId })
                .IsUnique();

            // Kontakty partnerské firmy jako účastníci aktivit
            modelBuilder.Entity<ActivityContactParticipant>()
                .HasOne(p => p.Activity)
                .WithMany(a => a.ContactParticipants)
                .HasForeignKey(p => p.ActivityId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ActivityContactParticipant>()
                .HasOne(p => p.Contact)
                .WithMany()
                .HasForeignKey(p => p.ContactId)
                .OnDelete(DeleteBehavior.Restrict);

            // Jeden kontakt může být u aktivity uveden pouze jednou
            modelBuilder.Entity<ActivityContactParticipant>()
                .HasIndex(p => new { p.ActivityId, p.ContactId })
                .IsUnique();


            // Vedoucí akce
            modelBuilder.Entity<Event>()
                .HasOne(e => e.Leader)
                .WithMany()
                .HasForeignKey(e => e.LeaderId)
                .OnDelete(DeleteBehavior.Restrict);
            // Pracovní pozice interních osob GEORGE
            modelBuilder.Entity<InternalPerson>()
                .HasOne(p => p.PositionLookup)
                .WithMany()
                .HasForeignKey(p => p.ContactPositionId)
                .OnDelete(DeleteBehavior.Restrict);
            // Vazba akce na marketingovou kampaň
            modelBuilder.Entity<Event>()
                .HasOne(e => e.MarketingCampaign)
                .WithMany()
                .HasForeignKey(e => e.MarketingCampaignId)
                .OnDelete(DeleteBehavior.SetNull);

            // Účastníci akce
            modelBuilder.Entity<EventParticipant>()
                .HasOne(p => p.Event)
                .WithMany(e => e.Participants)
                .HasForeignKey(p => p.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<EventParticipant>()
                .HasOne(p => p.InternalPerson)
                .WithMany()
                .HasForeignKey(p => p.InternalPersonId)
                .OnDelete(DeleteBehavior.Restrict);

            // Jeden pracovník může být u akce uveden pouze jednou
            modelBuilder.Entity<EventParticipant>()
                .HasIndex(p => new { p.EventId, p.InternalPersonId })
                .IsUnique();

           // Dokumenty akce
            modelBuilder.Entity<EventAttachment>()
                .HasOne(a => a.Event)
                .WithMany(e => e.Attachments)
                .HasForeignKey(a => a.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            // Číselník typů akcí
            modelBuilder.Entity<Event>()
                .HasOne(e => e.EventTypeLookup)
                .WithMany()
                .HasForeignKey(e => e.EventTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Vazba úkolu na akci
            modelBuilder.Entity<CrmTask>()
                .HasOne(t => t.Event)
                .WithMany()
                .HasForeignKey(t => t.EventId)
                .OnDelete(DeleteBehavior.SetNull);
            // Externí účastníci akce
            modelBuilder.Entity<EventExternalParticipant>()
                .HasOne(p => p.Event)
                .WithMany(e => e.ExternalParticipants)
                .HasForeignKey(p => p.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<EventExternalParticipant>()
                .HasOne(p => p.Contact)
                .WithMany()
                .HasForeignKey(p => p.ContactId)
                .OnDelete(DeleteBehavior.Restrict);

            // Jeden kontakt může být u akce uveden pouze jednou
            modelBuilder.Entity<EventExternalParticipant>()
                .HasIndex(p => new { p.EventId, p.ContactId })
                .IsUnique();
        }
    }
}
