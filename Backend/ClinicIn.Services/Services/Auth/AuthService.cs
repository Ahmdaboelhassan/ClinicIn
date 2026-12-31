using ClinicIn.Domain.Entities.AUTH;
using ClinicIn.Domain.Entities.SH;
using ClinicIn.Domain.Enums;
using ClinicIn.Domain.IRepositories;
using ClinicIn.Services.DTOs;
using ClinicIn.Services.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace ClinicIn.Services.Services.Auth;

public interface IAuthService
{
    Task<ResultResponse<AuthResponse>> Login(LoginReq model);
    Task<ResultResponse<AuthResponse>> SelectCompany(SelectCompanyReq model);
    Task<ResultResponse<AccessDto>> Me();
    Task<ResultResponse<CompanyInfoDto>> GetCompanyByCode(string code);
}

public class AuthService : IAuthService
{
    private readonly ITokenService _tokenService;
    private readonly IPageAccessService _pageAccess;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStringLocalizer _localizer;
    private readonly UserManager<AppUser> _userManager;
    private readonly IHttpContextAccessor _context;

    public AuthService(ITokenService tokenService, IPageAccessService pageAccess, IUnitOfWork unitOfWork,
        IStringLocalizer localizer, UserManager<AppUser> userManager, IHttpContextAccessor context)
    {
        _tokenService = tokenService;
        _pageAccess = pageAccess;
        _unitOfWork = unitOfWork;
        _localizer = localizer;
        _userManager = userManager;
        _context = context;
    }

    public async Task<ResultResponse<AuthResponse>> Login(LoginReq model)
    {
        var invalid = ResultFactory.Error<AuthResponse>(_localizer["InvalidUsernamePasswordCode"]);

        var tenantCode = model.TenantCode.Trim();
        var company = await _unitOfWork.Companies.Get(c => c.TenantCode == tenantCode);
        if (company is null) return invalid;

        var userName = _userManager.NormalizeName(model.UserName.Trim());
        var user = await _userManager.Users.IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.CompanyId == company.Id && u.NormalizedUserName == userName && !u.IsDeleted);
        if (user is null) return invalid;

        // Five wrong passwords lock the account for a few minutes.
        if (await _userManager.IsLockedOutAsync(user))
            return ResultFactory.Error<AuthResponse>(_localizer["LockedOut"]);

        if (!await _userManager.CheckPasswordAsync(user, model.Password))
        {
            await _userManager.AccessFailedAsync(user);
            return invalid;
        }
        await _userManager.ResetAccessFailedCountAsync(user);

        if (!company.IsActive)
            return ResultFactory.Error<AuthResponse>(_localizer["InActiveCompany"]);

        var branchInactive = user.BranchId is not null && !await _unitOfWork.Branches.AsQueryable().IgnoreQueryFilters()
            .AnyAsync(b => b.Id == user.BranchId && b.IsActive && !b.IsDeleted);
        if (!user.IsActive || (user.Role != ERole.SuperAdmin && branchInactive))
            return ResultFactory.Error<AuthResponse>(_localizer["InactiveUser"]);

        return ResultFactory.Success(await CreateResponse(user, company, user.BranchId), _localizer["LoginSuccessfully"].Value);
    }

    // Super admin only: returns a new token that works inside the chosen company.
    public async Task<ResultResponse<AuthResponse>> SelectCompany(SelectCompanyReq model)
    {
        var current = _context.HttpContext.GetCurrentUser();
        var user = await _userManager.Users.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == current.UserId);

        if (user is not { IsActive: true, IsDeleted: false, Role: ERole.SuperAdmin })
            return ResultFactory.Error<AuthResponse>(_localizer["NotAllowed"], statusCode: StatusCodes.Status403Forbidden);

        var company = await _unitOfWork.Companies.Get(model.CompanyId);
        if (company is null)
            return ResultFactory.Error<AuthResponse>(_localizer["CompanyNotFound"], statusCode: StatusCodes.Status404NotFound);

        if (model.BranchId is not null && !await _unitOfWork.Branches.AsQueryable().IgnoreQueryFilters()
                .AnyAsync(b => b.Id == model.BranchId && b.CompanyId == company.Id && !b.IsDeleted))
            return ResultFactory.Error<AuthResponse>(_localizer["BranchNotFound"], statusCode: StatusCodes.Status404NotFound);

        return ResultFactory.Success(await CreateResponse(user, company, model.BranchId));
    }

    public async Task<ResultResponse<AccessDto>> Me()
    {
        var current = _context.HttpContext.GetCurrentUser();
        var company = await _unitOfWork.Companies.Get(current.CompanyId);

        return ResultFactory.Success(new AccessDto
        {
            UserName = current.UserName,
            Role = current.Role,
            CompanyId = current.CompanyId,
            CompanyName = company?.Name ?? "",
            UserPagesIds = await _pageAccess.GetPageIds(current.UserId, current.Role, current.CompanyId)
        });
    }

    public async Task<ResultResponse<CompanyInfoDto>> GetCompanyByCode(string code)
    {
        var company = await _unitOfWork.Companies.Get(c => c.TenantCode == code.Trim());

        if (company is null)
            return ResultFactory.Error<CompanyInfoDto>(_localizer["CompanyNotFound"], statusCode: StatusCodes.Status404NotFound);
        if (!company.IsActive)
            return ResultFactory.Error<CompanyInfoDto>(_localizer["InActiveCompany"]);

        return ResultFactory.Success(new CompanyInfoDto { Name = company.Name, Logo = company.Logo });
    }

    private async Task<AuthResponse> CreateResponse(AppUser user, Company company, int? branchId)
    {
        var (token, expireOn) = _tokenService.CreateToken(user, company.Id, branchId);

        return new AuthResponse
        {
            Token = token,
            ExpireOn = expireOn,
            UserName = user.UserName!,
            Role = user.Role,
            CompanyId = company.Id,
            CompanyName = company.Name,
            UserPagesIds = await _pageAccess.GetPageIds(user.Id, user.Role, company.Id)
        };
    }
}
