using ClinicIn.Domain.Entities.AUTH;
using Microsoft.AspNetCore.Identity;

namespace ClinicIn.Infrastructure.Identity;

// Identity's own validator requires user names to be unique across all companies.
// Uniqueness per company is checked by the services and by a database index.
public class TenantUsernameValidator : IUserValidator<AppUser>
{
    public Task<IdentityResult> ValidateAsync(UserManager<AppUser> manager, AppUser user) => Task.FromResult(IdentityResult.Success);
}
