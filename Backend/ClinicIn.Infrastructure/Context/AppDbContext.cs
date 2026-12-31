using ClinicIn.Domain.BaseModels;
using ClinicIn.Domain.Entities.AUTH;
using ClinicIn.Domain.Entities.Clinic;
using ClinicIn.Domain.Entities.SH;
using ClinicIn.Services.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ClinicIn.Infrastructure.Context;

public partial class AppDbContext : IdentityUserContext<AppUser, int>
{
    private readonly IHttpContextAccessor? _httpContextAccessor;

    // Read on every query rather than once in the constructor: the context can be
    // created before the request has been authenticated.
    private int CurrentCompanyId => _httpContextAccessor?.HttpContext.FindCurrentUser()?.CompanyId ?? 0;
    private int? CurrentUserId => _httpContextAccessor?.HttpContext.FindCurrentUser()?.UserId;

    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<SystemPage> SystemPages => Set<SystemPage>();
    public DbSet<CompanyPage> CompanyPages => Set<CompanyPage>();
    public DbSet<UsersPage> UsersPages => Set<UsersPage>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<PatientHabit> PatientHabits => Set<PatientHabit>();
    public DbSet<PatientChronicDisease> PatientChronicDiseases => Set<PatientChronicDisease>();

    public AppDbContext(DbContextOptions<AppDbContext> options, IHttpContextAccessor? httpContextAccessor = null) : base(options)
        => _httpContextAccessor = httpContextAccessor;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Ignore<IdentityUserClaim<int>>();
        modelBuilder.Ignore<IdentityUserLogin<int>>();
        modelBuilder.Ignore<IdentityUserToken<int>>();
        modelBuilder.Ignore<IdentityUserPasskey<int>>();

        modelBuilder.Entity<AppUser>(b =>
        {
            b.ToTable("Users", "Auth");
            // User names are unique inside a company, not across the system.
            b.HasIndex(u => u.NormalizedUserName).HasDatabaseName("UserNameIndex").IsUnique(false);
            b.HasIndex(u => new { u.CompanyId, u.NormalizedUserName }).IsUnique().HasFilter("[IsDeleted] = 0");
        });

        modelBuilder.Entity<Company>().HasIndex(c => c.TenantCode).IsUnique().HasFilter("[IsDeleted] = 0");
        modelBuilder.Entity<CompanyPage>().HasIndex(p => new { p.CompanyId, p.SystemPageId }).IsUnique();
        modelBuilder.Entity<UsersPage>().HasIndex(p => new { p.UserId, p.PageId }).IsUnique();

        // Rows are soft deleted, so the database never needs to cascade.
        foreach (var foreignKey in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            foreignKey.DeleteBehavior = DeleteBehavior.Restrict;

        ApplyGlobalFilters(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        ApplyAudit();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyAudit();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    private void ApplyAudit()
    {
        var now = DateTime.UtcNow;
        var userId = CurrentUserId;

        foreach (var entry in ChangeTracker.Entries().ToList())
        {
            // New rows get the current company unless the caller chose one, either by id
            // or through the Company navigation (the id is still 0 for a new company).
            if (entry is { State: EntityState.Added, Entity: ICompanyScoped { CompanyId: 0 } scoped } && CurrentCompanyId != 0
                && entry.References.FirstOrDefault(r => r.Metadata.Name == nameof(BaseEntity.Company))?.CurrentValue is null)
                scoped.CompanyId = CurrentCompanyId;

            if (entry is { State: EntityState.Deleted, Entity: ISoftDeleted deleted })
            {
                entry.State = EntityState.Modified;
                deleted.IsDeleted = true;
                deleted.DeletedAt = now;
                deleted.DeletedBy = userId;
            }

            if (entry.Entity is not IAudited audited) continue;

            if (entry.State == EntityState.Added)
            {
                audited.CreatedAt = now;
                audited.CreatedBy = userId;
            }
            else if (entry.State == EntityState.Modified)
            {
                audited.UpdatedAt = now;
                audited.UpdateBy = userId;
                entry.Property(nameof(IAudited.CreatedAt)).IsModified = false;
                entry.Property(nameof(IAudited.CreatedBy)).IsModified = false;
            }
        }
    }
}
