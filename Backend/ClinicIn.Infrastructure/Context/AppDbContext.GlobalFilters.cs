using ClinicIn.Domain.BaseModels;
using ClinicIn.Domain.Entities.AUTH;
using ClinicIn.Domain.Entities.Clinic;
using ClinicIn.Domain.Entities.SH;
using Microsoft.EntityFrameworkCore;

namespace ClinicIn.Infrastructure.Context;

// Filters must use members of the context itself, so EF Core re-reads them per request
// instead of baking the first request's company into the cached model.
public partial class AppDbContext
{
    private void ApplyGlobalFilters(ModelBuilder modelBuilder)
    {
        // Soft delete + company scoped
        ApplyCompanyAndSoftDeleteFilter<AppUser>(modelBuilder);
        ApplyCompanyAndSoftDeleteFilter<Branch>(modelBuilder);
        ApplyCompanyAndSoftDeleteFilter<Patient>(modelBuilder);
        ApplyCompanyAndSoftDeleteFilter<PatientHabit>(modelBuilder);
        ApplyCompanyAndSoftDeleteFilter<PatientChronicDisease>(modelBuilder);

        // Company scoped only
        modelBuilder.Entity<CompanyPage>().HasQueryFilter(m => m.CompanyId == CurrentCompanyId);
        modelBuilder.Entity<UsersPage>().HasQueryFilter(m => m.CompanyPage!.CompanyId == CurrentCompanyId);

        // Soft delete only: the tenants themselves
        modelBuilder.Entity<Company>().HasQueryFilter(m => !m.IsDeleted);
    }

    private void ApplyCompanyAndSoftDeleteFilter<T>(ModelBuilder modelBuilder) where T : class, ICompanyScoped, ISoftDeleted
        => modelBuilder.Entity<T>().HasQueryFilter(m => !m.IsDeleted && m.CompanyId == CurrentCompanyId);
}
