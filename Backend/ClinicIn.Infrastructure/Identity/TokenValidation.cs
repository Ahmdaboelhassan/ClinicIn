using ClinicIn.Domain.Enums;
using ClinicIn.Infrastructure.Context;
using ClinicIn.Services.Extensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicIn.Infrastructure.Identity;

// Checks every token against the database, so that deactivating or deleting a user,
// or changing their role or password, takes effect on the next request.
public static class TokenValidation
{
    public static async Task ValidateAsync(TokenValidatedContext context)
    {
        var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
        var claims = context.Principal!.ToCurrentUser();

        var user = claims is null ? null : await db.Users.IgnoreQueryFilters().AsNoTracking()
            .Include(u => u.Company).Include(u => u.Branch)
            .FirstOrDefaultAsync(u => u.Id == claims.UserId);

        var valid = user is { IsActive: true, IsDeleted: false }
            && user.Role == claims!.Role
            && user.SecurityStamp == context.Principal!.FindFirst(AppClaims.SecurityStamp)?.Value;

        // A super admin may be working in another company than their own.
        if (valid && user!.Role == ERole.SuperAdmin)
            valid = await db.Companies.AnyAsync(c => c.Id == claims!.CompanyId);
        else if (valid)
            valid = user!.CompanyId == claims!.CompanyId
                && user.Company is { IsActive: true, IsDeleted: false }
                && user.Branch is null or { IsActive: true, IsDeleted: false };

        if (!valid) context.Fail("The token is no longer valid.");
    }
}
