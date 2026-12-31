using ClinicIn.Domain.Entities.AUTH;
using ClinicIn.Domain.IRepositories;
using ClinicIn.Infrastructure.Context;

namespace ClinicIn.Infrastructure.Repositories;

public class CompanyPageRepository : Repository<CompanyPage>, ICompanyPageRepository
{
    public CompanyPageRepository(AppDbContext context) : base(context) { }
}
