using ClinicIn.Entities.Auth;
using ClinicIn.Pages;
using ClinicIn.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.Security.Claims;
using Volo.Abp.Users;
using IdentityUser = Volo.Abp.Identity.IdentityUser;

namespace ClinicIn.Services.Auth;

/* The staff accounts of a clinic, their role and the pages they can open.
 * Someone who is not an admin can manage only accounts that have no more access
 * than they do, so the Users page cannot be used to gain extra access.
 * Super admin accounts are invisible here.
 */
[Authorize(ClinicInPermissions.Pages.Users)]
public class StaffUserAppService : ClinicInAppService, IStaffUserAppService
{
    private readonly IRepository<UserPage, int> _userPageRepository;
    private readonly IIdentityUserRepository _userRepository;
    private readonly IdentityUserManager _userManager;

    private readonly SuperAdminChecker _superAdminChecker;
    private readonly ICurrentPrincipalAccessor _principal;

    public StaffUserAppService(
        IRepository<UserPage, int> userPageRepository,
        IIdentityUserRepository userRepository,
        IdentityUserManager userManager,
        SuperAdminChecker superAdminChecker,
        ICurrentPrincipalAccessor principal)
    {
        _userPageRepository = userPageRepository;
        _userRepository = userRepository;
        _userManager = userManager;
        _superAdminChecker = superAdminChecker;
        _principal = principal;
    }

    public virtual async Task<List<StaffUserDto>> GetListAsync()
    {
        var users = await _userRepository.GetListAsync(sorting: nameof(IdentityUser.UserName));
        var pages = (await _userPageRepository.GetListAsync()).ToLookup(x => x.UserId, x => x.Page);
        var result = new List<StaffUserDto>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            if (!roles.Contains(ClinicInRoles.SuperAdmin))
            {
                result.Add(ToDto(user, ClinicInRoles.Staff.FirstOrDefault(roles.Contains) ?? string.Empty, pages[user.Id]));
            }
        }

        return result;
    }

    public virtual async Task<StaffUserDto> CreateAsync(CreateUpdateStaffUserDto input)
    {
        if (input.Password.IsNullOrWhiteSpace())
        {
            throw new UserFriendlyException(L["PasswordRequired"]);
        }

        CheckStaffRole(input.Role);
        await CheckCanGrantAsync(input.Role, input.Pages);

        var user = new IdentityUser(GuidGenerator.Create(), input.UserName.Trim(), input.Email.Trim(), CurrentTenant.Id);
        user.SetIsActive(input.IsActive);
        Check(await _userManager.CreateAsync(user, input.Password!));

        Check(await _userManager.AddToRoleAsync(user, input.Role));
        await SetPagesAsync(user.Id, input);

        return ToDto(user, input.Role, StoredPages(input));
    }

    public virtual async Task<StaffUserDto> UpdateAsync(Guid id, CreateUpdateStaffUserDto input)
    {
        var user = await GetManageableUserAsync(id);
        var roles = await _userManager.GetRolesAsync(user);
        var wasAdmin = roles.Contains(ClinicInRoles.Admin);

        CheckStaffRole(input.Role);

        // Stops an admin from locking themselves out.
        if (id == CurrentUser.GetId() && (!input.IsActive || (wasAdmin && input.Role != ClinicInRoles.Admin)))
        {
            throw new UserFriendlyException(L["CannotRemoveOwnAccess"]);
        }

        await CheckCanGrantAsync(input.Role, input.Pages);

        Check(await _userManager.SetUserNameAsync(user, input.UserName.Trim()));
        Check(await _userManager.SetEmailAsync(user, input.Email.Trim()));
        user.SetIsActive(input.IsActive);
        Check(await _userManager.UpdateAsync(user));

        // A staff member has one staff role. Other roles are left as they are.
        foreach (var role in ClinicInRoles.Staff.Where(x => x != input.Role && roles.Contains(x)))
        {
            Check(await _userManager.RemoveFromRoleAsync(user, role));
        }

        if (!roles.Contains(input.Role))
        {
            Check(await _userManager.AddToRoleAsync(user, input.Role));
        }

        if (!input.Password.IsNullOrWhiteSpace())
        {
            Check(await _userManager.RemovePasswordAsync(user));
            Check(await _userManager.AddPasswordAsync(user, input.Password!));
        }

        await SetPagesAsync(id, input);

        return ToDto(user, input.Role, StoredPages(input));
    }

    public virtual async Task DeleteAsync(Guid id)
    {
        if (id == CurrentUser.GetId())
        {
            throw new UserFriendlyException(L["CannotRemoveOwnAccess"]);
        }

        var user = await GetManageableUserAsync(id);
        await _userPageRepository.DeleteAsync(x => x.UserId == id);
        Check(await _userManager.DeleteAsync(user));
    }

    private async Task<IdentityUser> GetManageableUserAsync(Guid id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString())
                   ?? throw new EntityNotFoundException(typeof(IdentityUser), id);

        var roles = await _userManager.GetRolesAsync(user);
        if (roles.Contains(ClinicInRoles.SuperAdmin))
        {
            throw new EntityNotFoundException(typeof(IdentityUser), id);
        }

        var pages = (await _userPageRepository.GetListAsync(x => x.UserId == id)).Select(x => x.Page);
        await CheckCanGrantAsync(roles.Contains(ClinicInRoles.Admin) ? ClinicInRoles.Admin : null, pages);

        return user;
    }

    /* Throws unless the current user holds all of the given access. */
    private async Task CheckCanGrantAsync(string? role, IEnumerable<ESystemPages> pages)
    {
        if (await _superAdminChecker.FindAsync(_principal.Principal) is not null)
        {
            return;
        }

        var me = await _userManager.GetByIdAsync(CurrentUser.GetId());
        if (await _userManager.IsInRoleAsync(me, ClinicInRoles.Admin))
        {
            return;
        }

        var myPages = (await _userPageRepository.GetListAsync(x => x.UserId == me.Id)).Select(x => x.Page);
        if (role == ClinicInRoles.Admin || pages.Except(myPages).Any())
        {
            throw new UserFriendlyException(L["CannotGrantMoreThanOwnAccess"]);
        }
    }

    private async Task SetPagesAsync(Guid userId, CreateUpdateStaffUserDto input)
    {
        await _userPageRepository.DeleteAsync(x => x.UserId == userId, autoSave: true);

        await _userPageRepository.InsertManyAsync(
            StoredPages(input).Select(x => new UserPage(CurrentTenant.Id, userId, x)),
            autoSave: true);
    }

    // Admins open everything through their role, so no pages are stored for them.
    private static List<ESystemPages> StoredPages(CreateUpdateStaffUserDto input)
    {
        return input.Role == ClinicInRoles.Admin ? [] : input.Pages.Distinct().Where(Enum.IsDefined).ToList();
    }

    private void CheckStaffRole(string role)
    {
        if (!ClinicInRoles.Staff.Contains(role))
        {
            throw new UserFriendlyException(L["InvalidRole"]);
        }
    }

    private void Check(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new UserFriendlyException(string.Join(" ", result.Errors.Select(x => x.Description)));
        }
    }

    private static StaffUserDto ToDto(IdentityUser user, string role, IEnumerable<ESystemPages> pages)
    {
        return new StaffUserDto
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            IsActive = user.IsActive,
            Role = role,
            Pages = pages.ToList()
        };
    }
}
