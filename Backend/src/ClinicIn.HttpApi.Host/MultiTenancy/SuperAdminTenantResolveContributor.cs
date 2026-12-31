using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Users;

namespace ClinicIn.MultiTenancy;

/* ABP keeps a signed in user in their own tenant. This lets a super admin,
 * who belongs to none, open the clinic named in the __tenant header.
 * It only picks the clinic: permissions are still checked against the database.
 */
public class SuperAdminTenantResolveContributor : TenantResolveContributorBase
{
    public override string Name => "SuperAdmin";

    public override Task ResolveAsync(ITenantResolveContext context)
    {
        var user = context.ServiceProvider.GetRequiredService<ICurrentUser>();
        if (!user.IsAuthenticated || user.TenantId is not null || !user.IsInRole(ClinicInRoles.SuperAdmin))
        {
            return Task.CompletedTask;
        }

        var clinic = context.ServiceProvider.GetRequiredService<IHttpContextAccessor>()
            .HttpContext?.Request.Headers["__tenant"].ToString();

        if (!string.IsNullOrWhiteSpace(clinic))
        {
            context.TenantIdOrName = clinic;
        }

        return Task.CompletedTask;
    }
}
