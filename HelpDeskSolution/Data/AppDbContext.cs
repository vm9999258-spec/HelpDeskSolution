using HelpDeskSolution.Models.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
namespace HelpDeskSolution.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { 
        }

        public DbSet<Tenant> Tenants { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Role> Roles { get; set; } = null!;
        public DbSet<Ticket> Tickets { get; set; } = null!;
        public DbSet<TicketMessage> TicketMessages { get; set; } = null!;
        public DbSet<Attachment> Attachments { get; set; } = null!;
        public DbSet<Client> Clients { get; set; } = null!;
        public DbSet<ClientContact> ClientContacts { get; set; } = null!;
        public DbSet<Queue> Queues { get; set; } = null!;
        public DbSet<SlaPolicy> SlaPolicies { get; set; } = null!;
        public DbSet<Integration> Integrations { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Tenant>(b =>
            {
                b.HasKey(x => x.Id);
                b.Property(x => x.Name).HasMaxLength(200).IsRequired();
                b.HasIndex(x => x.Domain).IsUnique();
            });

            builder.Entity<User>(b =>
            {
                b.HasKey(x => x.Id);
                b.Property(x => x.Email).HasMaxLength(200).IsRequired();
                b.HasOne(x => x.Tenant).WithMany(t => t.Users).HasForeignKey(x => x.TenantId);
            });

            builder.Entity<Ticket>(b =>
            {
                b.HasKey(x => x.Id);
                b.Property(x => x.Subject).HasMaxLength(500).IsRequired();
                b.Property(x => x.Description).IsRequired();
                b.HasIndex(x => new { x.TenantId, x.Status });
                b.HasIndex(x => new { x.TenantId, x.Priority });
                b.HasOne(x => x.Tenant).WithMany(t => t.Tickets).HasForeignKey(x => x.TenantId);
            });

            builder.Entity<TicketMessage>(b =>
            {
                b.HasKey(x => x.Id);
                b.HasOne(x => x.Ticket).WithMany(t => t.Messages).HasForeignKey(x => x.TicketId);
            });

            // Additional configurations omitted for brevity but follow same pattern
        }
    }
}
