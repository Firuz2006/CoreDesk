using CoreDesk.Shared.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CoreDesk.Server.Data;

public class ApplicationDbContext : IdentityDbContext<Employee>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Self-referencing manager relationship
        builder.Entity<Employee>()
            .HasOne(e => e.Manager)
            .WithMany(e => e.DirectReports)
            .HasForeignKey(e => e.ManagerId)
            .OnDelete(DeleteBehavior.SetNull);

        // Asset -> Employee
        builder.Entity<Asset>()
            .HasOne(a => a.AssignedTo)
            .WithMany(e => e.Assets)
            .HasForeignKey(a => a.AssignedToId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<Asset>()
            .HasIndex(a => a.SerialNumber)
            .IsUnique();

        // LeaveRequest -> Employee (applicant)
        builder.Entity<LeaveRequest>()
            .HasOne(l => l.Employee)
            .WithMany(e => e.LeaveRequests)
            .HasForeignKey(l => l.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        // LeaveRequest -> Employee (reviewer) - no navigation property
        builder.Entity<LeaveRequest>()
            .HasOne<Employee>()
            .WithMany()
            .HasForeignKey(l => l.ReviewedById)
            .OnDelete(DeleteBehavior.SetNull);

        // Notification indexes
        builder.Entity<Notification>()
            .HasIndex(n => n.TargetEmployeeId);

        builder.Entity<Notification>()
            .HasIndex(n => n.IsGlobal);
    }
}
