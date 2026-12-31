using System.ComponentModel.DataAnnotations;

namespace ClinicIn.Domain.BaseModels;

public class BaseNamedEntity : BaseEntity
{
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(200)]
    public string? NameEn { get; set; }
    public bool IsActive { get; set; }
    public string? Description { get; set; }
}
