using System.ComponentModel.DataAnnotations;

namespace ClinicIn.Services.DTOs;

public class SelectListItem
{
    public int Value { get; set; }
    public string Text { get; set; } = string.Empty;
}

public class CompanyDto
{
    public int Id { get; set; }
    public int Code { get; set; }
    [Required, StringLength(200)] public string Name { get; set; } = string.Empty;
    [StringLength(200)] public string? NameEn { get; set; }
    [Required, StringLength(50)] public string TenantCode { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string? Description { get; set; }
    public string? Phone { get; set; }
    public string? Telephone { get; set; }
    public string? Address { get; set; }
    public byte[]? Logo { get; set; }
    public List<int> PageIds { get; set; } = new();
}

public class BranchDto
{
    public int Id { get; set; }
    public int Code { get; set; }
    [Required, StringLength(200)] public string Name { get; set; } = string.Empty;
    [StringLength(200)] public string? NameEn { get; set; }
    public bool IsActive { get; set; }
    public string? Description { get; set; }
    public string? Address { get; set; }
    public string? Manager { get; set; }
    public string? Phone { get; set; }
    public string? Telephone { get; set; }
}

public class SystemPageDto
{
    public int Id { get; set; }
    [Required, StringLength(200)] public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
