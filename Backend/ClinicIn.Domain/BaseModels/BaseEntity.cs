using System.ComponentModel.DataAnnotations.Schema;
using ClinicIn.Domain.Entities.SH;

namespace ClinicIn.Domain.BaseModels;

public class BaseEntity : IAudited, ISoftDeleted, ICompanyScoped
{
    public int Id { get; set; }
    public int Code { get; set; }
    public int CompanyId { get; set; }
    public int? BranchId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public int? CreatedBy { get; set; }
    public int? UpdateBy { get; set; }
    public int? DeletedBy { get; set; }
    public bool IsDeleted { get; set; }

    [ForeignKey(nameof(CompanyId))]
    public Company? Company { get; set; }

    [ForeignKey(nameof(BranchId))]
    public Branch? Branch { get; set; }
}
