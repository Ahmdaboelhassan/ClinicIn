using ClinicIn.Domain.Enums;

namespace ClinicIn.Services.DTOs;

public class CurrentUserDto
{
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public int CompanyId { get; set; }
    public int? BranchId { get; set; }
    public ERole Role { get; set; }
    public bool IsSuperAdmin => Role == ERole.SuperAdmin;
    public bool IsAdminOrSuperAdmin => Role <= ERole.Admin;
}
