using System.Security.Claims;
using System.Text;
using ClinicIn.Domain.Entities.AUTH;
using ClinicIn.Services.Config;
using ClinicIn.Services.Extensions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace ClinicIn.Services.Services.Auth;

public interface ITokenService
{
    // companyId differs from the user's own only when a super admin selects a company.
    (string Token, DateTime ExpireOn) CreateToken(AppUser user, int companyId, int? branchId);
}

public class TokenService : ITokenService
{
    private readonly JWT _jwt;
    public TokenService(IOptions<JWT> jwt) => _jwt = jwt.Value;

    public (string Token, DateTime ExpireOn) CreateToken(AppUser user, int companyId, int? branchId)
    {
        var expireOn = DateTime.UtcNow.AddMinutes(_jwt.DurationInMinutes);
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = _jwt.Issuer,
            Audience = _jwt.Audience,
            Expires = expireOn,
            Subject = new ClaimsIdentity(
            [
                new Claim(AppClaims.UserId, user.Id.ToString()),
                new Claim(AppClaims.UserName, user.UserName!),
                new Claim(AppClaims.CompanyId, companyId.ToString()),
                new Claim(AppClaims.BranchId, branchId?.ToString() ?? ""),
                new Claim(AppClaims.Role, user.Role.ToString()),
                new Claim(AppClaims.SecurityStamp, user.SecurityStamp ?? "")
            ]),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key)), SecurityAlgorithms.HmacSha256)
        });

        return (token, expireOn);
    }
}
