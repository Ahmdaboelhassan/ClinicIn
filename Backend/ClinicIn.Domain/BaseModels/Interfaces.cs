namespace ClinicIn.Domain.BaseModels;

public interface ISoftDeleted
{
    DateTime? DeletedAt { get; set; }
    int? DeletedBy { get; set; }
    bool IsDeleted { get; set; }
}

// Rows of this entity belong to one company (tenant) and are filtered by it.
public interface ICompanyScoped
{
    int CompanyId { get; set; }
}

// Filled in by AppDbContext when saving.
public interface IAudited
{
    DateTime CreatedAt { get; set; }
    DateTime? UpdatedAt { get; set; }
    int? CreatedBy { get; set; }
    int? UpdateBy { get; set; }
}
