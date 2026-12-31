using ClinicIn.Domain.Entities.AUTH;
using ClinicIn.Domain.Enums;
using ClinicIn.Services.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ClinicIn.Services.Services.Clinic;

public interface IDoctorsService
{
    Task<ResultResponse<List<SelectListItem>>> GetAllSelectList();
}

// Doctors are users with the Doctor role. They are created on the Users page.
public class DoctorsService : IDoctorsService
{
    private readonly UserManager<AppUser> _userManager;
    public DoctorsService(UserManager<AppUser> userManager) => _userManager = userManager;

    public async Task<ResultResponse<List<SelectListItem>>> GetAllSelectList()
        => ResultFactory.Success(await _userManager.Users
            .Where(u => u.Role == ERole.Doctor && u.IsActive)
            .Select(u => new SelectListItem { Value = u.Id, Text = u.FullName ?? u.UserName! })
            .ToListAsync());
}
