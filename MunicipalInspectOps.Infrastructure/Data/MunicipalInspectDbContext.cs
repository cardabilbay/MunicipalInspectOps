namespace MunicipalInspectOps.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using MunicipalInspectOps.Core.Models;

public class MunicipalInspectDbContext : DbContext
{
    public MunicipalInspectDbContext(DbContextOptions<MunicipalInspectDbContext> options)
        : base(options)
    {
    }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<District> Districts => Set<District>();
    public DbSet<EstablishmentCategory> EstablishmentCategories => Set<EstablishmentCategory>();
    public DbSet<Establishment> Establishments => Set<Establishment>();
    public DbSet<InspectorTeam> InspectorTeams => Set<InspectorTeam>();
    public DbSet<InspectionCase> InspectionCases => Set<InspectionCase>();
    public DbSet<InspectionVisit> InspectionVisits => Set<InspectionVisit>();
    public DbSet<ViolationRecord> ViolationRecords => Set<ViolationRecord>();
    public DbSet<FollowUpAction> FollowUpActions => Set<FollowUpAction>();
    public DbSet<StatusHistory> StatusHistories => Set<StatusHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Role configuration
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.HasIndex(e => e.Name).IsUnique();
        });

        // AppUser configuration
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(50);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();

            entity.HasOne(e => e.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.InspectorTeam)
                .WithMany(t => t.Members)
                .HasForeignKey(e => e.InspectorTeamId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // District configuration
        modelBuilder.Entity<District>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Code).IsRequired().HasMaxLength(10);
            entity.HasIndex(e => e.Code).IsUnique();
        });

        // EstablishmentCategory configuration
        modelBuilder.Entity<EstablishmentCategory>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
        });

        // Establishment configuration
        modelBuilder.Entity<Establishment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Address).IsRequired().HasMaxLength(500);
            entity.Property(e => e.OwnerName).HasMaxLength(100);
            entity.Property(e => e.OwnerPhone).HasMaxLength(20);
            entity.Property(e => e.LicenseNumber).HasMaxLength(50);

            entity.HasOne(e => e.District)
                .WithMany(d => d.Establishments)
                .HasForeignKey(e => e.DistrictId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Category)
                .WithMany(c => c.Establishments)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // InspectorTeam configuration
        modelBuilder.Entity<InspectorTeam>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Code).IsRequired().HasMaxLength(10);
            entity.HasIndex(e => e.Code).IsUnique();

            entity.HasOne(e => e.District)
                .WithMany(d => d.InspectorTeams)
                .HasForeignKey(e => e.DistrictId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.TeamLeader)
                .WithMany()
                .HasForeignKey(e => e.TeamLeaderId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // InspectionCase configuration
        modelBuilder.Entity<InspectionCase>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CaseNumber).IsRequired().HasMaxLength(20);
            entity.HasIndex(e => e.CaseNumber).IsUnique();
            entity.Property(e => e.Description).IsRequired().HasMaxLength(1000);
            entity.Property(e => e.Notes).HasMaxLength(2000);

            entity.HasOne(e => e.Establishment)
                .WithMany(est => est.InspectionCases)
                .HasForeignKey(e => e.EstablishmentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.AssignedTeam)
                .WithMany(t => t.AssignedCases)
                .HasForeignKey(e => e.AssignedTeamId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.CreatedBy)
                .WithMany()
                .HasForeignKey(e => e.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // InspectionVisit configuration
        modelBuilder.Entity<InspectionVisit>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Findings).IsRequired().HasMaxLength(2000);
            entity.Property(e => e.Recommendations).HasMaxLength(1000);

            entity.HasOne(e => e.InspectionCase)
                .WithMany(c => c.Visits)
                .HasForeignKey(e => e.InspectionCaseId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.PerformedBy)
                .WithMany()
                .HasForeignKey(e => e.PerformedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ViolationRecord configuration
        modelBuilder.Entity<ViolationRecord>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ViolationCode).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Description).IsRequired().HasMaxLength(1000);
            entity.Property(e => e.Location).IsRequired().HasMaxLength(200);
            entity.Property(e => e.CorrectiveAction).HasMaxLength(500);

            entity.HasOne(e => e.InspectionCase)
                .WithMany(c => c.Violations)
                .HasForeignKey(e => e.InspectionCaseId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.InspectionVisit)
                .WithMany()
                .HasForeignKey(e => e.InspectionVisitId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // FollowUpAction configuration
        modelBuilder.Entity<FollowUpAction>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Action).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).IsRequired().HasMaxLength(1000);
            entity.Property(e => e.CompletionNotes).HasMaxLength(500);

            entity.HasOne(e => e.InspectionCase)
                .WithMany(c => c.FollowUpActions)
                .HasForeignKey(e => e.InspectionCaseId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.ViolationRecord)
                .WithMany(v => v.FollowUpActions)
                .HasForeignKey(e => e.ViolationRecordId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.ReInspectionCase)
                .WithOne()
                .HasForeignKey<FollowUpAction>(e => e.ReInspectionCaseId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // StatusHistory configuration
        modelBuilder.Entity<StatusHistory>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Reason).HasMaxLength(500);

            entity.HasOne(e => e.InspectionCase)
                .WithMany(c => c.StatusHistory)
                .HasForeignKey(e => e.InspectionCaseId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.ChangedBy)
                .WithMany()
                .HasForeignKey(e => e.ChangedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
