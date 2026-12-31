using ClinicIn.Domain.Entities.SH;
using ClinicIn.Domain.IRepositories;
using ClinicIn.Infrastructure.Context;

namespace ClinicIn.Infrastructure.Repositories;

public class CompanyRepository : Repository<Company>, ICompanyRepository
{
    public CompanyRepository(AppDbContext context) : base(context) { }
}
