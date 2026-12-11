using LeaveFlow.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace LeaveFlow.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.FullName).HasMaxLength(120).IsRequired();
            entity.Property(u => u.Email).HasMaxLength(180).IsRequired();
            entity.Property(u => u.PasswordHash).IsRequired();

            entity.HasOne(u => u.Manager)
                .WithMany()
                .HasForeignKey(u => u.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LeaveRequest>(entity =>
        {
            entity.Property(l => l.Reason).HasMaxLength(500).IsRequired();
            entity.Property(l => l.ReviewerComment).HasMaxLength(500);

            entity.HasOne(l => l.Employee)
                .WithMany(u => u.LeaveRequests)
                .HasForeignKey(l => l.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(l => l.ReviewedBy)
                .WithMany()
                .HasForeignKey(l => l.ReviewedById)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(l => new { l.EmployeeId, l.Status });
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.Property(a => a.EntityName).HasMaxLength(80).IsRequired();
            entity.Property(a => a.Action).HasMaxLength(80).IsRequired();
            entity.Property(a => a.OldValue).HasMaxLength(200);
            entity.Property(a => a.NewValue).HasMaxLength(200);

            entity.HasOne(a => a.PerformedByUser)
                .WithMany()
                .HasForeignKey(a => a.PerformedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(a => new { a.EntityName, a.EntityId });
        });
    }
}
