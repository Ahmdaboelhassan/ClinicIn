using ClinicIn.Domain.Entities.AUTH;
using ClinicIn.Domain.IRepositories;
using ClinicIn.Infrastructure.Context;

namespace ClinicIn.Infrastructure.Repositories;

public class SystemPageRepository : Repository<SystemPage>, ISystemPageRepository
{
    public SystemPageRepository(AppDbContext context) : base(context) { }
}
