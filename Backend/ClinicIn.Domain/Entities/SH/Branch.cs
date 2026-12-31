using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ClinicIn.Domain.BaseModels;
using ClinicIn.Domain.Enums;

namespace ClinicIn.Domain.Entities.SH;

[Table("Branches", Schema = nameof(Schemes.ST))]
public class Branch : IAudited, ISoftDeleted, ICompanyScoped
{
    public int Id { get; set; }
    public int Code { get; set; }
    public int CompanyId { get; set; }
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(200)]
    public string? NameEn { get; set; }
    public bool IsActive { get; set; }
    public string? Description { get; set; }
    public string? Address { get; set; }
    public string? Manager { get; set; }
    public string? Phone { get; set; }
    public string? Telephone { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public int? CreatedBy { get; set; }
    public int? UpdateBy { get; set; }
    public int? DeletedBy { get; set; }
    public bool IsDeleted { get; set; }

    [ForeignKey(nameof(CompanyId))]
    public Company? Company { get; set; }
}
