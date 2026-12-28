using Microsoft.EntityFrameworkCore;
using QuanLyCBCS.Models;
using QuanLyCBCS.Models.Leave;

namespace QuanLyCBCS.Data;

public class ApplicationDbContext : DbContext
{
    public DbSet<Personnel> Personnel { get; set; }

    public DbSet<User> Users
    {
        get;
        set;
    }
    public DbSet<AuditLog> AuditLogs
    {
        get;
        set;
    }

    public DbSet<LeaveRequest> LeaveRequests
    => Set<LeaveRequest>();

    public DbSet<LeaveBalance> LeaveBalances
        => Set<LeaveBalance>();

    public DbSet<LeaveApprovalHistory> LeaveApprovalHistories
        => Set<LeaveApprovalHistory>();

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                @"Server=.\VANTRUNG;
                  Database=QuanLyCBCS_New;
                  Trusted_Connection=True;
                  TrustServerCertificate=True;
                  MultipleActiveResultSets=True;
                  Connect Timeout=30",
                sqlOptions =>
                {
                    // Cho phép truy vấn chạy tối đa 60 giây.
                    sqlOptions.CommandTimeout(60);
                });
        }
    }

    protected override void OnModelCreating(
    ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Personnel>()
            .Property(x => x.HeSoLuong)
            .HasPrecision(5, 2);

        modelBuilder.Entity<MissionPersonnel>()
            .HasOne(x => x.Mission)
            .WithMany(x => x.MissionPersonnels)
            .HasForeignKey(x => x.MissionId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MissionPersonnel>()
            .HasOne(x => x.Personnel)
            .WithMany(x => x.MissionPersonnels)
            .HasForeignKey(x => x.PersonnelId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserPermission>()
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserPermission>()
            .HasOne(x => x.Permission)
            .WithMany()
            .HasForeignKey(x => x.PermissionId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserPermission>()
            .HasIndex(x => new { x.UserId, x.PermissionId })
            .IsUnique();

        // =====================================
        // LEAVE REQUEST
        // =====================================

        modelBuilder.Entity<LeaveRequest>()
            .HasOne(x => x.Personnel)
            .WithMany()
            .HasForeignKey(x => x.PersonnelId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LeaveRequest>()
            .HasIndex(x => new
            {
                x.PersonnelId,
                x.StartDate,
                x.EndDate
            });

        modelBuilder.Entity<LeaveRequest>()
            .HasIndex(x => x.Status);

        // =====================================
        // LEAVE BALANCE
        // =====================================

        modelBuilder.Entity<LeaveBalance>()
            .HasOne(x => x.Personnel)
            .WithMany()
            .HasForeignKey(x => x.PersonnelId)
            .OnDelete(DeleteBehavior.Restrict);

        // Mỗi CBCS chỉ có một bảng phép cho mỗi năm.
        modelBuilder.Entity<LeaveBalance>()
            .HasIndex(x => new
            {
                x.PersonnelId,
                x.Year
            })
            .IsUnique();

        // =====================================
        // LEAVE APPROVAL HISTORY
        // =====================================

        modelBuilder.Entity<LeaveApprovalHistory>()
            .HasOne(x => x.LeaveRequest)
            .WithMany(x => x.ApprovalHistories)
            .HasForeignKey(x => x.LeaveRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<LeaveApprovalHistory>()
            .HasIndex(x => new
            {
                x.LeaveRequestId,
                x.ActionAt
            });
    }

    public DbSet<Mission> Missions
        => Set<Mission>();

    public DbSet<MissionPersonnel>
        MissionPersonnel
            => Set<MissionPersonnel>();

    public DbSet<PersonnelHistory>
        PersonnelHistories
    {
        get;
        set;
    }

    public DbSet<Permission> Permissions { get; set; }
    public DbSet<RolePermission> RolePermissions { get; set; }
    public DbSet<UserPermission> UserPermissions { get; set; }
}