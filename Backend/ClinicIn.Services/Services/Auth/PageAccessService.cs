using ClinicIn.Domain.Enums;
using ClinicIn.Domain.IRepositories;
using ClinicIn.Services.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ClinicIn.Services.Services.Auth;

// The single place that decides which pages a user has. Used by [HasPermission] and at login.
public interface IPageAccessService
{
    Task<List<int>> GetPageIds(int userId, ERole role, int companyId);
}

public class PageAccessService : IPageAccessService
{
    private readonly IUnitOfWork _unitOfWork;
    public PageAccessService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public Task<List<int>> GetPageIds(int userId, ERole role, int companyId)
    {
        if (role == ERole.SuperAdmin)
            return _unitOfWork.SystemPages.SelectAll(p => p.IsActive, p => p.Id);

        // Filters are ignored because at login there is no current company yet.
        var companyPages = _unitOfWork.CompanyPages.AsQueryable().IgnoreQueryFilters()
            .Where(p => p.CompanyId == companyId && p.IsActive && p.SystemPage!.IsActive);

        if (role != ERole.Admin)
        {
            var userPages = _unitOfWork.UsersPages.AsQueryable().IgnoreQueryFilters().Where(u => u.UserId == userId);
            companyPages = companyPages.Where(p => userPages.Any(u => u.PageId == p.Id));
        }

        return companyPages.Select(p => p.SystemPageId).ToListAsync();
    }
}
