using ClinicIn.Domain.Entities.AUTH;
using ClinicIn.Domain.IRepositories;
using ClinicIn.Infrastructure.Context;

namespace ClinicIn.Infrastructure.Repositories;

public class UsersPageRepository : Repository<UsersPage>, IUsersPageRepository
{
    public UsersPageRepository(AppDbContext context) : base(context) { }
}
