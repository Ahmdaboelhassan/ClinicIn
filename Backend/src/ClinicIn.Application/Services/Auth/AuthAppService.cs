using ClinicIn.Entities.Auth;
using ClinicIn.Pages;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Authorization;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.Security.Claims;
using Volo.Abp.TenantManagement;
using Volo.Abp.Users;
using IdentityUser = Volo.Abp.Identity.IdentityUser;

namespace ClinicIn.Services.Auth;

[Authorize]
public class AuthAppService : ClinicInAppService, IAuthAppService
{
    private readonly IRepository<UserPage, int> _userPageRepository;
    private readonly IdentityUserManager _userManager;
    private readonly ITenantRepository _tenantRepository;
    private readonly SuperAdminChecker _superAdminChecker;
    private readonly ICurrentPrincipalAccessor _principal;

    public AuthAppService(
        IRepository<UserPage, int> userPageRepository,
        IdentityUserManager userManager,
        ITenantRepository tenantRepository,
        SuperAdminChecker superAdminChecker,
        ICurrentPrincipalAccessor principal)
    {
        _userPageRepository = userPageRepository;
        _userManager = userManager;
        _tenantRepository = tenantRepository;
        _superAdminChecker = superAdminChecker;
        _principal = principal;
    }

    public virtual async Task<UserAccessDto> GetMyAccessAsync()
    {
        var superAdmin = await _superAdminChecker.FindAsync(_principal.Principal);
        if (superAdmin is not null)
        {
            return ToDto(superAdmin, ClinicInRoles.SuperAdmin, Enum.GetValues<ESystemPages>());
        }

        var user = await _userManager.FindByIdAsync(CurrentUser.GetId().ToString());
        if (user is not { IsActive: true })
        {
            throw new AbpAuthorizationException();
        }

        var roles = await _userManager.GetRolesAsync(user);
        var role = ClinicInRoles.Staff.FirstOrDefault(roles.Contains) ?? string.Empty;
        var pages = role == ClinicInRoles.Admin
            ? Enum.GetValues<ESystemPages>()
            : (await _userPageRepository.GetListAsync(x => x.UserId == user.Id)).Select(x => x.Page);

        return ToDto(user, role, pages);
    }

    public virtual async Task<List<ClinicDto>> GetClinicsAsync()
    {
        if (await _superAdminChecker.FindAsync(_principal.Principal) is null)
        {
            throw new AbpAuthorizationException();
        }

        var clinics = await _tenantRepository.GetListAsync(sorting: nameof(Tenant.Name));

        return clinics.Select(x => new ClinicDto { Id = x.Id, Name = x.Name }).ToList();
    }

    private static UserAccessDto ToDto(IdentityUser user, string role, IEnumerable<ESystemPages> pages)
    {
        return new UserAccessDto { UserName = user.UserName, Role = role, Pages = pages.ToList() };
    }
}
