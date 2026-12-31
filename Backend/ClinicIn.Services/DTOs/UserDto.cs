using System.ComponentModel.DataAnnotations;
using ClinicIn.Domain.Enums;

namespace ClinicIn.Services.DTOs;

public class UserDto
{
    public int Id { get; set; }
    [Required, StringLength(256)] public string UserName { get; set; } = string.Empty;
    [StringLength(200)] public string? FullName { get; set; }
    [EmailAddress, StringLength(256)] public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public bool IsActive { get; set; }
    public ERole Role { get; set; }
    public int? BranchId { get; set; }
    // Required for a new user. When editing, empty keeps the current password.
    public string? Password { get; set; }
    // ESystemPages values. Ignored for admins, who have every page of the clinic.
    public List<int> PageIds { get; set; } = new();
    public byte? Gender { get; set; }
    public DateOnly? Birthdate { get; set; }
    public string? Address { get; set; }
    public string? Title { get; set; }
    public int? SpecialtyId { get; set; }
}
