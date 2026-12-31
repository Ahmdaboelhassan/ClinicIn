using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ClinicIn.Domain.BaseModels;
using ClinicIn.Domain.Enums;

namespace ClinicIn.Domain.Entities.SH;

// A clinic: the tenant.
[Table("Company", Schema = nameof(Schemes.ST))]
public class Company : IAudited, ISoftDeleted
{
    public int Id { get; set; }
    public int Code { get; set; }
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(200)]
    public string? NameEn { get; set; }
    // Typed on the login screen
    [MaxLength(50)]
    public string TenantCode { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string? Description { get; set; }
    public string? Phone { get; set; }
    public string? Telephone { get; set; }
    public string? Address { get; set; }
    public byte[]? Logo { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public int? CreatedBy { get; set; }
    public int? UpdateBy { get; set; }
    public int? DeletedBy { get; set; }
    public bool IsDeleted { get; set; }
}
