using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ConstructionMRP.Domain.Entities;
using ConstructionMRP.Domain.Enums;

namespace ConstructionMRP.API.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Project> Projects => Set<Project>();
    public DbSet<BOQItem> BOQItems => Set<BOQItem>();
    public DbSet<BOQRevisionLog> BOQRevisionLogs => Set<BOQRevisionLog>();
    public DbSet<Material> Materials => Set<Material>();
    public DbSet<ProjectMaterialStock> ProjectMaterialStocks => Set<ProjectMaterialStock>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<GRNHeader> GRNHeaders => Set<GRNHeader>();
    public DbSet<GRNLineItem> GRNLineItems => Set<GRNLineItem>();
    public DbSet<MaterialIssue> MaterialIssues => Set<MaterialIssue>();
    public DbSet<DailyLogHeader> DailyLogHeaders => Set<DailyLogHeader>();
    public DbSet<LaborAttendance> LaborAttendances => Set<LaborAttendance>();
    public DbSet<WorkProgress> WorkProgressEntries => Set<WorkProgress>();
    public DbSet<SitePhoto> SitePhotos => Set<SitePhoto>();
    public DbSet<Subcontractor> Subcontractors => Set<Subcontractor>();
    public DbSet<RABill> RABills => Set<RABill>();
    public DbSet<RABillLineItem> RABillLineItems => Set<RABillLineItem>();
    public DbSet<RABillPayment> RABillPayments => Set<RABillPayment>();
    public DbSet<RetentionLedger> RetentionLedgers => Set<RetentionLedger>();
    public DbSet<ProjectUserAccess> ProjectUserAccesses => Set<ProjectUserAccess>();
    public DbSet<SyncQueue> SyncQueues => Set<SyncQueue>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // ---- Soft delete global query filters ----
        builder.Entity<Project>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<BOQItem>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<Material>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<Supplier>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<GRNHeader>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<MaterialIssue>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<DailyLogHeader>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<Subcontractor>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<RABill>().HasQueryFilter(e => !e.IsDeleted);

        // ---- Projects ----
        builder.Entity<Project>();

        // ---- BOQItems ----
        builder.Entity<BOQItem>(e =>
        {
            e.HasIndex(b => new { b.ProjectId, b.ItemCode })
             .IsUnique()
             .HasFilter("\"IsDeleted\" = false");
            e.Ignore(b => b.Amount); // computed property
        });

        // ---- Materials ----
        builder.Entity<Material>(e =>
        {
            e.HasIndex(m => m.Code).IsUnique().HasFilter("\"IsDeleted\" = false");
        });

        // ---- ProjectMaterialStock ----
        builder.Entity<ProjectMaterialStock>(e =>
        {
            e.HasIndex(s => new { s.ProjectId, s.MaterialId }).IsUnique();
        });

        // ---- GRNLineItems ----

        // ---- MaterialIssues ----

        // ---- DailyLog unique constraint ----
        builder.Entity<DailyLogHeader>(e =>
        {
            e.HasIndex(d => new { d.ProjectId, d.LogDate })
             .IsUnique()
             .HasFilter("\"IsDeleted\" = false");
        });

        // ---- WorkProgress ----

        // ---- Subcontractor ----

        // ---- RABill ----

        // ---- RABillLineItem ----

        // ---- RABillPayment ----

        // ---- RetentionLedger ----

        // ---- SyncQueue JSONB ----

        // Identity tables use default AspNet* names in SQLite
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Modified)
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = DateTime.UtcNow;
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            }
        }
        return base.SaveChangesAsync(cancellationToken);
    }
}
