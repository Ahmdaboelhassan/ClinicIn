using ClinicIn.Pages;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ClinicIn.Services.Auth;

public class UserAccessDto
{
    public string UserName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public List<ESystemPages> Pages { get; set; } = new();
}

public class ClinicDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class StaffUserDto
{
    public Guid Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string Role { get; set; } = string.Empty;
    public List<ESystemPages> Pages { get; set; } = new();
}

public class CreateUpdateStaffUserDto
{
    [Required]
    [StringLength(256)]
    public string UserName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(256)]
    public string Email { get; set; } = string.Empty;

    /* Required for a new user. When editing, leave empty to keep the current one. */
    [StringLength(128)]
    public string? Password { get; set; }

    public bool IsActive { get; set; } = true;

    /* One of the staff roles: admin, Doctor or Receptionist. */
    [Required]
    public string Role { get; set; } = string.Empty;

    public List<ESystemPages> Pages { get; set; } = new();
}
