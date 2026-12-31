using System.ComponentModel.DataAnnotations;
using ClinicIn.Domain.Enums;

namespace ClinicIn.Services.DTOs;

public class LoginReq
{
    [Required] public string TenantCode { get; set; } = string.Empty;
    [Required] public string UserName { get; set; } = string.Empty;
    [Required] public string Password { get; set; } = string.Empty;
}

public class SelectCompanyReq
{
    public int CompanyId { get; set; }
    public int? BranchId { get; set; }
}

// What the signed in user may see.
public class AccessDto
{
    public string UserName { get; set; } = string.Empty;
    public ERole Role { get; set; }
    public int CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public List<int> UserPagesIds { get; set; } = new();
}

public class AuthResponse : AccessDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpireOn { get; set; }
}

public class CompanyInfoDto
{
    public string Name { get; set; } = string.Empty;
    public byte[]? Logo { get; set; }
}
