using ClinicIn.Entities.Auth;
using ClinicIn.Permissions;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading.Tasks;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;

namespace ClinicIn.Services.Auth;

/* Grants a page permission to the users that have the page assigned, and everything
 * to a super admin. Admins get their permissions from the "admin" role, like any
 * ABP permission.
 */
public class PagePermissionValueProvider : PermissionValueProvider
{
    public const string ProviderName = "UserPage";

    private readonly IRepository<UserPage, int> _userPageRepository;
    private readonly IIdentityUserRepository _userRepository;

    private readonly SuperAdminChecker _superAdminChecker;

    public PagePermissionValueProvider(
        IPermissionStore permissionStore,
        IRepository<UserPage, int> userPageRepository,
        IIdentityUserRepository userRepository,
        SuperAdminChecker superAdminChecker)
        : base(permissionStore)
    {
        _userPageRepository = userPageRepository;
        _userRepository = userRepository;
        _superAdminChecker = superAdminChecker;
    }

    public override string Name => ProviderName;

    public override async Task<PermissionGrantResult> CheckAsync(PermissionValueCheckContext context)
    {
        if (await _superAdminChecker.FindAsync(context.Principal) is not null)
        {
            return PermissionGrantResult.Granted;
        }

        var granted = await GetGrantedAsync(context.Principal);

        return granted.Contains(context.Permission.Name)
            ? PermissionGrantResult.Granted
            : PermissionGrantResult.Undefined;
    }

    public override async Task<MultiplePermissionGrantResult> CheckAsync(PermissionValuesCheckContext context)
    {
        var result = new MultiplePermissionGrantResult(context.Permissions.Select(x => x.Name).ToArray());

        var isSuperAdmin = await _superAdminChecker.FindAsync(context.Principal) is not null;
        var granted = isSuperAdmin ? result.Result.Keys.ToHashSet() : await GetGrantedAsync(context.Principal);

        foreach (var name in result.Result.Keys.Where(granted.Contains).ToList())
        {
            result.Result[name] = PermissionGrantResult.Granted;
        }

        return result;
    }

    private async Task<HashSet<string>> GetGrantedAsync(ClaimsPrincipal? principal)
    {
        var userId = principal?.FindUserId();
        if (userId is null)
        {
            return new HashSet<string>();
        }

        // A deactivated user loses their pages even while their token is still valid.
        var user = await _userRepository.FindAsync(userId.Value, includeDetails: false);
        if (user is not { IsActive: true })
        {
            return new HashSet<string>();
        }

        var pages = await _userPageRepository.GetListAsync(x => x.UserId == userId.Value);

        return pages.Select(x => ClinicInPermissions.Pages.For(x.Page)).ToHashSet();
    }
}
