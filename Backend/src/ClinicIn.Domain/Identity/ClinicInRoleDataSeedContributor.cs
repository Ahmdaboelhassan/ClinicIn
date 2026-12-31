using Microsoft.AspNetCore.Identity;
using System;
using Microsoft.Extensions.Configuration;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Guids;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Uow;
using IdentityRole = Volo.Abp.Identity.IdentityRole;
using IdentityUser = Volo.Abp.Identity.IdentityUser;

namespace ClinicIn.Identity;

public class ClinicInRoleDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly IdentityRoleManager _roleManager;
    private readonly IdentityUserManager _userManager;
    private readonly IGuidGenerator _guidGenerator;
    private readonly ICurrentTenant _currentTenant;
    private readonly IConfiguration _configuration;

    public ClinicInRoleDataSeedContributor(
        IdentityRoleManager roleManager,
        IdentityUserManager userManager,
        IGuidGenerator guidGenerator,
        ICurrentTenant currentTenant,
        IConfiguration configuration)
    {
        _roleManager = roleManager;
        _userManager = userManager;
        _guidGenerator = guidGenerator;
        _currentTenant = currentTenant;
        _configuration = configuration;
    }

    [UnitOfWork]
    public virtual async Task SeedAsync(DataSeedContext context)
    {
        using (_currentTenant.Change(context.TenantId))
        {
            await CreateRoleAsync(ClinicInRoles.Doctor);
            await CreateRoleAsync(ClinicInRoles.Receptionist);

            if (context.TenantId is null)
            {
                await CreateSuperAdminAsync();
            }
        }
    }

    /* Created only where a password is configured, so that a deployment
     * without the setting has no super admin account.
     */
    private async Task CreateSuperAdminAsync()
    {
        var password = _configuration["SuperAdmin:Password"];
        if (password.IsNullOrWhiteSpace())
        {
            return;
        }

        await CreateRoleAsync(ClinicInRoles.SuperAdmin);

        if (await _userManager.FindByNameAsync(ClinicInRoles.SuperAdmin) is not null)
        {
            return;
        }

        var user = new IdentityUser(_guidGenerator.Create(), ClinicInRoles.SuperAdmin, "superadmin@clinicin.local");
        Check(await _userManager.CreateAsync(user, password!));
        Check(await _userManager.AddToRoleAsync(user, ClinicInRoles.SuperAdmin));
    }

    private async Task CreateRoleAsync(string name)
    {
        if (await _roleManager.FindByNameAsync(name) is null)
        {
            var role = new IdentityRole(_guidGenerator.Create(), name, _currentTenant.Id) { IsStatic = true };
            Check(await _roleManager.CreateAsync(role));
        }
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new AbpException(string.Join(" ", result.Errors.Select(x => x.Description)));
        }
    }
}
