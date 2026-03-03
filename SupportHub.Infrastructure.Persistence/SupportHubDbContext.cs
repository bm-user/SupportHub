using Microsoft.EntityFrameworkCore;
using SupportHub.Domain.Entities;
using SupportHub.Domain.Enums;

namespace SupportHub.Infrastructure.Persistence;

public class SupportHubDbContext : DbContext
{
    public SupportHubDbContext(DbContextOptions<SupportHubDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers { get; set; }
    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<Agent> Agents { get; set; }
    public DbSet<Comment> Comments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Customer
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.CreatedAtUtc).IsRequired().HasDefaultValueSql("GETUTCDATE()");
            entity.Property(c => c.Name).IsRequired().HasMaxLength(200);
            entity.Property(c => c.Email).IsRequired().HasMaxLength(256);
            entity.HasIndex(c => c.Email).IsUnique();
        });

        // Agent
        modelBuilder.Entity<Agent>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.DisplayName).IsRequired().HasMaxLength(200);
            entity.Property(a => a.Email).IsRequired().HasMaxLength(256);
            entity.HasIndex(a => a.Email).IsUnique();
            entity.Property(a => a.CreatedAtUtc).IsRequired().HasDefaultValueSql("GETUTCDATE()");
        });

        // Ticket
        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Title).IsRequired().HasMaxLength(300);
            entity.Property(t => t.Description).IsRequired();
            entity.Property(t => t.CreatedAtUtc).IsRequired().HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(t => t.Customer)
                .WithMany(c => c.Tickets)
                .HasForeignKey(t => t.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(t => t.AssignedAgent)
                .WithMany(a => a.AssignedTickets)
                .HasForeignKey(t => t.AssignedAgentId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Comment - belongs to Ticket and Customer (audit trail)
        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Body).IsRequired();
            entity.Property(c => c.CreatedAtUtc).IsRequired().HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(c => c.Ticket)
                .WithMany(t => t.Comments)
                .HasForeignKey(c => c.TicketId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(c => c.Customer)
                .WithMany(c => c.Comments)
                .HasForeignKey(c => c.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        base.OnModelCreating(modelBuilder);
    }
}