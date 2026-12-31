using ClinicIn.Domain.Enums;
using ClinicIn.Services.Extensions;
using ClinicIn.Services.Services.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ClinicIn.Attributes;

// [HasPermission(ESystemPages.X)]  the user needs the page
// [HasPermission(ERole.Admin)]     the user needs that role or a stronger one
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public class HasPermissionAttribute : Attribute, IAsyncAuthorizationFilter
{
    private readonly ESystemPages? _page;
    private readonly ERole? _role;

    public HasPermissionAttribute(ESystemPages page) => _page = page;
    public HasPermissionAttribute(ERole role) => _role = role;

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.FindCurrentUser();
        if (user is null)
        {
            context.Result = new ChallengeResult();
            return;
        }

        if (user.IsSuperAdmin) return;

        // A higher number is a weaker role.
        if (_role is not null && user.Role > _role)
        {
            context.Result = new ForbidResult();
            return;
        }

        if (_page is not null)
        {
            var access = context.HttpContext.RequestServices.GetRequiredService<IPageAccessService>();
            var pages = await access.GetPageIds(user.UserId, user.Role, user.CompanyId);
            if (!pages.Contains((int)_page))
                context.Result = new ForbidResult();
        }
    }
}
