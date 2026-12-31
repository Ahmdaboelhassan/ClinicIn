using System.Security.Claims;
using ClinicIn.Domain.Enums;
using ClinicIn.Services.DTOs;
using Microsoft.AspNetCore.Http;

namespace ClinicIn.Services.Extensions;

public static class AppClaims
{
    public const string UserId = "sub";
    public const string UserName = "name";
    public const string CompanyId = "CompanyId";
    public const string BranchId = "BranchId";
    public const string Role = "Role";
    public const string SecurityStamp = "Stamp";
}

public static class UserExtensions
{
    public static CurrentUserDto? ToCurrentUser(this ClaimsPrincipal principal)
    {
        if (principal.Identity?.IsAuthenticated != true
            || !int.TryParse(principal.FindFirstValue(AppClaims.UserId), out var userId)
            || !int.TryParse(principal.FindFirstValue(AppClaims.CompanyId), out var companyId)
            || !Enum.TryParse<ERole>(principal.FindFirstValue(AppClaims.Role), out var role))
            return null;

        return new CurrentUserDto
        {
            UserId = userId,
            UserName = principal.FindFirstValue(AppClaims.UserName) ?? "",
            CompanyId = companyId,
            BranchId = int.TryParse(principal.FindFirstValue(AppClaims.BranchId), out var branchId) ? branchId : null,
            Role = role
        };
    }

    public static CurrentUserDto? FindCurrentUser(this HttpContext? httpContext) => httpContext?.User.ToCurrentUser();

    public static CurrentUserDto GetCurrentUser(this HttpContext? httpContext)
        => httpContext.FindCurrentUser() ?? throw new UnauthorizedAccessException("User is not authenticated.");
}
