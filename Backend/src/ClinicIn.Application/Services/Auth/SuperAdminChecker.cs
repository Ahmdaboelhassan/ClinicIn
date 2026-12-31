using System.Security.Claims;
using System.Security.Principal;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;

namespace ClinicIn.Services.Auth;

public class SuperAdminChecker : ITransientDependency
{
    private readonly IdentityUserManager _userManager;
    private readonly ICurrentTenant _currentTenant;

    public SuperAdminChecker(IdentityUserManager userManager, ICurrentTenant currentTenant)
    {
        _userManager = userManager;
        _currentTenant = currentTenant;
    }

    /* The account behind the principal when it is an active super admin, otherwise null.
     * A clinic's own user never qualifies, whatever their roles are called.
     */
    public async Task<IdentityUser?> FindAsync(ClaimsPrincipal? principal)
    {
        var userId = principal?.FindUserId();
        if (userId is null || principal!.FindTenantId() is not null)
        {
            return null;
        }

        // The account is outside the clinic that is currently open.
        using (_currentTenant.Change(null))
        {
            var user = await _userManager.FindByIdAsync(userId.Value.ToString());

            return user is { IsActive: true } && await _userManager.IsInRoleAsync(user, ClinicInRoles.SuperAdmin)
                ? user
                : null;
        }
    }
}
