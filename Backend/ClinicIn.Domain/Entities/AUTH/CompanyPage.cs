using System.ComponentModel.DataAnnotations.Schema;
using ClinicIn.Domain.BaseModels;
using ClinicIn.Domain.Entities.SH;
using ClinicIn.Domain.Enums;

namespace ClinicIn.Domain.Entities.AUTH;

// The pages a clinic has, chosen by the super admin.
[Table("CompanyPages", Schema = nameof(Schemes.Auth))]
public class CompanyPage : IAudited, ICompanyScoped
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int SystemPageId { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int? CreatedBy { get; set; }
    public int? UpdateBy { get; set; }

    [ForeignKey(nameof(CompanyId))]
    public Company? Company { get; set; }

    [ForeignKey(nameof(SystemPageId))]
    public SystemPage? SystemPage { get; set; }
}
