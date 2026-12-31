using ClinicIn.Pages;
using ClinicIn.Permissions;
using ClinicIn.Services.Auth;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Security.Claims;
using Xunit;
using IdentityRole = Volo.Abp.Identity.IdentityRole;
using IdentityUser = Volo.Abp.Identity.IdentityUser;

namespace ClinicIn.EntityFrameworkCore.Auth;

[Collection(ClinicInTestConsts.CollectionDefinitionName)]
public class PagePermissionTests : ClinicInEntityFrameworkCoreTestBase
{
    private readonly IStaffUserAppService _staffUsers;
    private readonly IAuthAppService _auth;
    private readonly PagePermissionValueProvider _provider;
    private readonly IPermissionDefinitionManager _permissions;
    private readonly ICurrentPrincipalAccessor _principal;

    public PagePermissionTests()
    {
        _staffUsers = GetRequiredService<IStaffUserAppService>();
        _auth = GetRequiredService<IAuthAppService>();
        _provider = GetRequiredService<PagePermissionValueProvider>();
        _permissions = GetRequiredService<IPermissionDefinitionManager>();
        _principal = GetRequiredService<ICurrentPrincipalAccessor>();
    }

    [Fact]
    public async Task Should_grant_only_the_assigned_pages()
    {
        var user = await CreateAsync("reception", pages: ESystemPages.Patients);

        (await CheckAsync(user.Id, ClinicInPermissions.Pages.Patients)).ShouldBe(PermissionGrantResult.Granted);
        (await CheckAsync(user.Id, ClinicInPermissions.Pages.Doctors)).ShouldBe(PermissionGrantResult.Undefined);

        using (SignIn(user.Id))
        {
            var access = await _auth.GetMyAccessAsync();
            access.Role.ShouldBe(ClinicInRoles.Receptionist);
            access.Pages.ShouldBe(new[] { ESystemPages.Patients });
        }
    }

    [Fact]
    public async Task Should_grant_nothing_to_a_deactivated_user()
    {
        var user = await CreateAsync("former", isActive: false, pages: ESystemPages.Patients);

        (await CheckAsync(user.Id, ClinicInPermissions.Pages.Patients)).ShouldBe(PermissionGrantResult.Undefined);
    }

    [Fact]
    public async Task Should_not_let_a_user_give_more_access_than_they_have()
    {
        var manager = await CreateAsync("manager", pages: ESystemPages.Users);
        var doctorDesk = await CreateAsync("doctordesk", pages: ESystemPages.Doctors);

        using (SignIn(manager.Id))
        {
            await Should.ThrowAsync<UserFriendlyException>(() =>
                _staffUsers.CreateAsync(Input("boss", role: ClinicInRoles.Admin)));
            await Should.ThrowAsync<UserFriendlyException>(() =>
                _staffUsers.CreateAsync(Input("other", ClinicInRoles.Doctor, ESystemPages.Doctors)));
            // Changing the password of a stronger account would be a way in.
            await Should.ThrowAsync<UserFriendlyException>(() =>
                _staffUsers.UpdateAsync(doctorDesk.Id, Input("doctordesk")));
            await Should.ThrowAsync<UserFriendlyException>(() => _staffUsers.DeleteAsync(doctorDesk.Id));

            var peer = await _staffUsers.CreateAsync(Input("peer", ClinicInRoles.Doctor, ESystemPages.Users));
            peer.Pages.ShouldBe(new[] { ESystemPages.Users });
        }
    }

    [Fact]
    public async Task Should_give_a_super_admin_everything_in_every_clinic_and_hide_them()
    {
        var id = await CreateSuperAdminAsync();
        var clinic = Guid.NewGuid();

        using (GetRequiredService<ICurrentTenant>().Change(clinic))
        {
            (await CheckAsync(id, ClinicInPermissions.Pages.Users)).ShouldBe(PermissionGrantResult.Granted);

            using (SignIn(id))
            {
                (await _auth.GetMyAccessAsync()).Role.ShouldBe(ClinicInRoles.SuperAdmin);
            }
        }

        await AsAdminAsync(async () =>
        {
            (await _staffUsers.GetListAsync()).ShouldNotContain(x => x.Id == id);
            await Should.ThrowAsync<EntityNotFoundException>(() => _staffUsers.DeleteAsync(id));
            await Should.ThrowAsync<UserFriendlyException>(() =>
                _staffUsers.CreateAsync(Input("sneaky", ClinicInRoles.SuperAdmin)));
            return true;
        });
    }

    [Fact]
    public async Task Should_not_treat_a_clinic_user_as_super_admin()
    {
        var id = await CreateSuperAdminAsync();
        var principal = Principal(id);
        principal.Identities.First().AddClaim(new Claim(AbpClaimTypes.TenantId, Guid.NewGuid().ToString()));

        var found = await WithUnitOfWorkAsync(() => GetRequiredService<SuperAdminChecker>().FindAsync(principal));

        found.ShouldBeNull();
    }

    private Task<Guid> CreateSuperAdminAsync()
    {
        return WithUnitOfWorkAsync(async () =>
        {
            var users = GetRequiredService<IdentityUserManager>();
            (await GetRequiredService<IdentityRoleManager>()
                .CreateAsync(new IdentityRole(Guid.NewGuid(), ClinicInRoles.SuperAdmin))).Succeeded.ShouldBeTrue();

            var user = new IdentityUser(Guid.NewGuid(), "dev", "dev@clinic.test");
            (await users.CreateAsync(user, "Pass123!word")).Succeeded.ShouldBeTrue();
            (await users.AddToRoleAsync(user, ClinicInRoles.SuperAdmin)).Succeeded.ShouldBeTrue();
            return user.Id;
        });
    }

    private Task<StaffUserDto> CreateAsync(string name, bool isActive = true, params ESystemPages[] pages)
    {
        // The seeded admin creates the accounts the tests start from.
        return AsAdminAsync(async () =>
        {
            var input = Input(name, ClinicInRoles.Receptionist, pages);
            input.IsActive = isActive;
            return await _staffUsers.CreateAsync(input);
        });
    }

    private async Task<T> AsAdminAsync<T>(Func<Task<T>> action)
    {
        var admin = await GetRequiredService<IdentityUserManager>().FindByNameAsync("admin");
        using (SignIn(admin!.Id))
        {
            return await action();
        }
    }

    private IDisposable SignIn(Guid userId)
    {
        return _principal.Change(Principal(userId));
    }

    private static ClaimsPrincipal Principal(Guid userId)
    {
        return new ClaimsPrincipal(new ClaimsIdentity(
            new List<Claim> { new(AbpClaimTypes.UserId, userId.ToString()) }, "Test"));
    }

    private Task<PermissionGrantResult> CheckAsync(Guid userId, string permission)
    {
        return WithUnitOfWorkAsync(async () => await _provider.CheckAsync(
            new PermissionValueCheckContext(await _permissions.GetAsync(permission), Principal(userId))));
    }

    private static CreateUpdateStaffUserDto Input(string name, string role = ClinicInRoles.Receptionist, params ESystemPages[] pages)
    {
        return new CreateUpdateStaffUserDto
        {
            UserName = name,
            Email = name + "@clinic.test",
            Password = "Pass123!word",
            Role = role,
            Pages = new List<ESystemPages>(pages)
        };
    }
}
