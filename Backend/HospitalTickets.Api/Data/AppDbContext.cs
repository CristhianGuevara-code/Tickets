
using HospitalTickets.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace HospitalTickets.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // ==========================================
    // DB SETS
    // ==========================================

    public DbSet<RoleEntity> Roles => Set<RoleEntity>();
    public DbSet<UserEntity> Users => Set<UserEntity>();
    public DbSet<RefreshTokenEntity> RefreshTokens => Set<RefreshTokenEntity>();

    public DbSet<DepartmentEntity> Departments => Set<DepartmentEntity>();
    public DbSet<AssetTypeEntity> AssetTypes => Set<AssetTypeEntity>();
    public DbSet<AssetEntity> Assets => Set<AssetEntity>();

    public DbSet<TicketStatusEntity> TicketStatuses => Set<TicketStatusEntity>();
    public DbSet<TicketCategoryEntity> TicketCategories => Set<TicketCategoryEntity>();
    public DbSet<TicketEntity> Tickets => Set<TicketEntity>();
    public DbSet<TicketActivityEntity> TicketActivities => Set<TicketActivityEntity>();
    public DbSet<NotificationEntity> Notifications => Set<NotificationEntity>();

    // ==========================================
    // MODEL CONFIGURATION
    // ==========================================

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ==========================================
        // USER RELATIONSHIPS
        // ==========================================

        modelBuilder.Entity<UserEntity>()
            .HasOne(u => u.Role)
            .WithMany()
            .HasForeignKey(u => u.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        // ==========================================
        // REFRESH TOKEN RELATIONSHIPS
        // ==========================================

        modelBuilder.Entity<RefreshTokenEntity>()
            .HasOne(rt => rt.User)
            .WithMany()
            .HasForeignKey(rt => rt.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // ==========================================
        // ASSET RELATIONSHIPS
        // ==========================================

        modelBuilder.Entity<AssetEntity>()
            .HasOne(a => a.AssetType)
            .WithMany()
            .HasForeignKey(a => a.AssetTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AssetEntity>()
            .HasOne(a => a.Department)
            .WithMany()
            .HasForeignKey(a => a.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);


        // ==========================================
        // TICKET RELATIONSHIPS
        // ==========================================

        // Department
        modelBuilder.Entity<TicketEntity>()
            .HasOne(t => t.Department)
            .WithMany()
            .HasForeignKey(t => t.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Status
        modelBuilder.Entity<TicketEntity>()
            .HasOne(t => t.Status)
            .WithMany()
            .HasForeignKey(t => t.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        // Category
        modelBuilder.Entity<TicketEntity>()
            .HasOne(t => t.Category)
            .WithMany()
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Asset (Optional)
        modelBuilder.Entity<TicketEntity>()
            .HasOne(t => t.Asset)
            .WithMany()
            .HasForeignKey(t => t.AssetId)
            .OnDelete(DeleteBehavior.Restrict);

        // User who created the ticket
        modelBuilder.Entity<TicketEntity>()
            .HasOne(t => t.CreatedByUser)
            .WithMany()
            .HasForeignKey(t => t.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Assigned technician (Optional)
        modelBuilder.Entity<TicketEntity>()
            .HasOne(t => t.AssignedTechnician)
            .WithMany()
            .HasForeignKey(t => t.AssignedTechnicianId)
            .OnDelete(DeleteBehavior.Restrict);

        // User who cancelled the ticket (Optional)
        modelBuilder.Entity<TicketEntity>()
            .HasOne(t => t.CancelledByUser)
            .WithMany()
            .HasForeignKey(t => t.CancelledByUserId)
            .OnDelete(DeleteBehavior.Restrict);


        // ==========================================
        // TICKET ACTIVITY RELATIONSHIPS
        // ==========================================

        modelBuilder.Entity<TicketActivityEntity>()
            .HasOne(ta => ta.Ticket)
            .WithMany()
            .HasForeignKey(ta => ta.TicketId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TicketActivityEntity>()
            .HasOne(ta => ta.User)
            .WithMany()
            .HasForeignKey(ta => ta.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // ==========================================
        // NOTIFICATION RELATIONSHIPS
        // ==========================================

        modelBuilder.Entity<NotificationEntity>()
            .HasOne(n => n.User)
            .WithMany()
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<NotificationEntity>()
            .HasOne(n => n.Ticket)
            .WithMany()
            .HasForeignKey(n => n.TicketId)
            .OnDelete(DeleteBehavior.Restrict);


        // ==========================================
        // UNIQUE INDEXES
        // ==========================================

        // Roles
        modelBuilder.Entity<RoleEntity>()
            .HasIndex(r => r.Name)
            .IsUnique();

        // Users
        modelBuilder.Entity<UserEntity>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Refresh Tokens
        modelBuilder.Entity<RefreshTokenEntity>()
            .HasIndex(rt => rt.TokenHash)
            .IsUnique();

        // Assets
        modelBuilder.Entity<AssetEntity>()
            .HasIndex(a => a.AssetCode)
            .IsUnique()
            .HasFilter("\"asset_code\" IS NOT NULL");

        // Ticket Statuses
        modelBuilder.Entity<TicketStatusEntity>()
            .HasIndex(ts => ts.Code)
            .IsUnique();

        // Tickets
        modelBuilder.Entity<TicketEntity>()
            .HasIndex(t => t.TicketNumber)
            .IsUnique();

        // Departments
        modelBuilder.Entity<DepartmentEntity>()
            .HasIndex(d => d.Name)
            .IsUnique();

        // Asset Types
        modelBuilder.Entity<AssetTypeEntity>()
            .HasIndex(at => at.Name)
            .IsUnique();

        // Ticket Categories
        modelBuilder.Entity<TicketCategoryEntity>()
            .HasIndex(tc => tc.Name)
            .IsUnique();


        // ==========================================
        // PERFORMANCE INDEXES
        // ==========================================

        // Refresh Tokens
        modelBuilder.Entity<RefreshTokenEntity>()
            .HasIndex(rt => rt.ExpiresAt);

        // Tickets
        modelBuilder.Entity<TicketEntity>()
            .HasIndex(t => t.CreatedAt);

        // Ticket Activities
        modelBuilder.Entity<TicketActivityEntity>()
            .HasIndex(ta => ta.CreatedAt);

        // Notifications
        modelBuilder.Entity<NotificationEntity>()
            .HasIndex(n => new { n.UserId, n.IsRead });





        // ==========================================
        // NOTIFICATION CONSTRAINTS
        // ==========================================

        modelBuilder.Entity<NotificationEntity>()
            .ToTable("notifications", table =>
            {
                table.HasCheckConstraint(
                    "CK_notifications_read_consistency",
                    "(is_read = 0 AND read_at IS NULL) OR (is_read = 1 AND read_at IS NOT NULL)"
                );
            });

        // ==========================================
        // TICKET CONSTRAINTS
        // ==========================================

        modelBuilder.Entity<TicketEntity>()
            .ToTable("tickets", table =>
            {
                table.HasCheckConstraint(
                    "CK_tickets_confirmation_consistency",
                    "(confirmed_at IS NULL AND confirmed_by IS NULL) OR " +
                    "(confirmed_at IS NOT NULL AND confirmed_by IS NOT NULL)"
                );

                table.HasCheckConstraint(
                    "CK_tickets_cancellation_consistency",
                    "(cancelled_at IS NULL AND cancelled_by_user_id IS NULL AND cancellation_reason IS NULL) OR " +
                    "(cancelled_at IS NOT NULL AND cancelled_by_user_id IS NOT NULL AND cancellation_reason IS NOT NULL)"
                );

                table.HasCheckConstraint(
                    "CK_tickets_priority",
                    "priority IN ('LOW', 'MEDIUM', 'HIGH', 'CRITICAL')"
                );

                table.HasCheckConstraint(
                    "CK_tickets_source",
                    "source IN ('MANUAL', 'WHATSAPP')"
                );
            });


    }
}
