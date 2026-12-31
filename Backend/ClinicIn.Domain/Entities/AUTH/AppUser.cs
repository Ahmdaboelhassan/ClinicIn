using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ClinicIn.Domain.BaseModels;
using ClinicIn.Domain.Entities.SH;
using ClinicIn.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace ClinicIn.Domain.Entities.AUTH;

// The staff of a clinic, doctors included. Patients are a separate table and do not sign in.
public class AppUser : IdentityUser<int>, ISoftDeleted, ICompanyScoped
{
    public int CompanyId { get; set; }
    public int? BranchId { get; set; }
    public ERole Role { get; set; }
    public bool IsActive { get; set; }

    [MaxLength(200)]
    public string? FullName { get; set; }
    public byte? Gender { get; set; }
    public DateOnly? Birthdate { get; set; }
    public string? Address { get; set; }

    // Doctors only
    public string? Title { get; set; }
    public int? SpecialtyId { get; set; }

    public DateTime? DeletedAt { get; set; }
    public int? DeletedBy { get; set; }
    public bool IsDeleted { get; set; }

    [ForeignKey(nameof(CompanyId))]
    public Company? Company { get; set; }

    [ForeignKey(nameof(BranchId))]
    public Branch? Branch { get; set; }

    public List<UsersPage> UsersPages { get; set; } = new();
}
