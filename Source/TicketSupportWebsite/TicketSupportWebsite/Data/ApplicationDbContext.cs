using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TicketSupportWebsite.Models.Entities;

namespace TicketSupportWebsite.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Ticket> Tickets => Set<Ticket>();
        public DbSet<TicketCategory> TicketCategories => Set<TicketCategory>();
        public DbSet<TicketPriority> TicketPriorities => Set<TicketPriority>();
        public DbSet<TicketStatus> TicketStatuses => Set<TicketStatus>();
        public DbSet<Service> Services => Set<Service>();
        public DbSet<ServiceType> ServiceTypes => Set<ServiceType>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
        public DbSet<Attachment> Attachments => Set<Attachment>();
        public DbSet<TicketFeedback> TicketFeedbacks => Set<TicketFeedback>();
        //public DbSet<Comment> Comments => Set<Comment>();
        public DbSet<Comment> Comments { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Cấu hình Ticket - Agent (rất quan trọng)
            builder.Entity<Ticket>()
                .HasOne(t => t.Agent)
                .WithMany(u => u.AssignedTickets)
                .HasForeignKey(t => t.AgentId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}