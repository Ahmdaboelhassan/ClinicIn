using ClinicIn.Domain.Entities.AUTH;
using ClinicIn.Domain.Enums;
using ClinicIn.Domain.IRepositories;
using ClinicIn.Services.DTOs;
using ClinicIn.Services.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace ClinicIn.Services.Services.Auth;

public interface IUsersService
{
    Task<ResultResponse<UserDto>> Get(int id);
    Task<ResultResponse<List<UserDto>>> GetAll();
    Task<ResultResponse<List<SelectListItem>>> GetAllCompanyPages();
    Task<ResultResponse<int>> Create(UserDto model);
    Task<ResultResponse<int>> Edit(UserDto model);
    Task<ResultResponse> Delete(int id);
}

// Every query goes through the company filter, so users of other clinics are never found.
public class UsersService : IUsersService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPageAccessService _pageAccess;
    private readonly IStringLocalizer _localizer;
    private readonly UserManager<AppUser> _userManager;
    private readonly CurrentUserDto _currentUser;

    public UsersService(IUnitOfWork unitOfWork, IPageAccessService pageAccess, IStringLocalizer localizer,
        UserManager<AppUser> userManager, IHttpContextAccessor context)
    {
        _unitOfWork = unitOfWork;
        _pageAccess = pageAccess;
        _localizer = localizer;
        _userManager = userManager;
        _currentUser = context.HttpContext.GetCurrentUser();
    }

    // The super admin account is not one of a clinic's staff.
    private IQueryable<AppUser> Staff => _userManager.Users.Where(u => u.Role != ERole.SuperAdmin);

    public async Task<ResultResponse<List<UserDto>>> GetAll()
    {
        var users = await Staff.Include(u => u.UsersPages).ThenInclude(p => p.CompanyPage)
            .AsNoTracking().OrderBy(u => u.UserName).ToListAsync();
        return ResultFactory.Success(users.Select(ToDto).ToList());
    }

    public async Task<ResultResponse<UserDto>> Get(int id)
    {
        var user = await Find(id);
        return user is null
            ? ResultFactory.Error<UserDto>(_localizer["UserNotFound"], statusCode: StatusCodes.Status404NotFound)
            : ResultFactory.Success(ToDto(user));
    }

    public async Task<ResultResponse<List<SelectListItem>>> GetAllCompanyPages()
        => ResultFactory.Success(await _unitOfWork.CompanyPages.SelectAll(
            p => p.IsActive && p.SystemPage!.IsActive,
            p => new SelectListItem { Value = p.SystemPageId, Text = p.SystemPage!.Name }));

    public async Task<ResultResponse<int>> Create(UserDto model)
    {
        var userName = model.UserName.Replace(" ", "");
        var error = await Validate(model, userName, null);
        if (error is null && string.IsNullOrWhiteSpace(model.Password))
            error = _localizer["PasswordIsRequired"];
        if (error is not null)
            return ResultFactory.Error<int>(error);

        var user = new AppUser { CompanyId = _currentUser.CompanyId };
        Apply(user, model, userName);
        user.UsersPages = (await CompanyPageIds(model)).Select(pageId => new UsersPage { PageId = pageId }).ToList();

        var result = await _userManager.CreateAsync(user, model.Password!);
        return result.Succeeded
            ? ResultFactory.Success(user.Id, _localizer["SavedSuccessfully"].Value)
            : ResultFactory.Error<int>(Describe(result));
    }

    public async Task<ResultResponse<int>> Edit(UserDto model)
    {
        var user = await Find(model.Id);
        if (user is null)
            return ResultFactory.Error<int>(_localizer["UserNotFound"], statusCode: StatusCodes.Status404NotFound);

        var userName = model.UserName.Replace(" ", "");
        var error = await Validate(model, userName, user);
        if (error is not null)
            return ResultFactory.Error<int>(error);

        // Checked and hashed before anything is changed, so a bad password saves nothing.
        if (!string.IsNullOrWhiteSpace(model.Password))
        {
            foreach (var validator in _userManager.PasswordValidators)
            {
                var check = await validator.ValidateAsync(_userManager, user, model.Password);
                if (!check.Succeeded) return ResultFactory.Error<int>(Describe(check));
            }
            user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, model.Password);
            user.SecurityStamp = Guid.NewGuid().ToString(); // signs the user out
        }

        Apply(user, model, userName);
        _unitOfWork.UsersPages.DeleteRange(user.UsersPages);
        user.UsersPages = (await CompanyPageIds(model)).Select(pageId => new UsersPage { UserId = user.Id, PageId = pageId }).ToList();

        var result = await _userManager.UpdateAsync(user);
        return result.Succeeded
            ? ResultFactory.Success(user.Id, _localizer["SavedSuccessfully"].Value)
            : ResultFactory.Error<int>(Describe(result));
    }

    public async Task<ResultResponse> Delete(int id)
    {
        var user = await Find(id);
        if (user is null)
            return ResultFactory.Error(_localizer["UserNotFound"], statusCode: StatusCodes.Status404NotFound);

        if (user.Id == _currentUser.UserId || (user.Role == ERole.Admin && !_currentUser.IsAdminOrSuperAdmin))
            return ResultFactory.Error(_localizer["NotAllowed"], statusCode: StatusCodes.Status403Forbidden);

        user.IsDeleted = true;
        user.DeletedBy = _currentUser.UserId;
        user.DeletedAt = DateTime.UtcNow;
        var result = await _userManager.UpdateAsync(user);

        return result.Succeeded
            ? ResultFactory.Success(_localizer["DeletedSuccessfully"].Value)
            : ResultFactory.Error(Describe(result));
    }

    private Task<AppUser?> Find(int id)
        => Staff.Include(u => u.UsersPages).ThenInclude(p => p.CompanyPage).FirstOrDefaultAsync(u => u.Id == id);

    // existing is null for a new user.
    private async Task<string?> Validate(UserDto model, string userName, AppUser? existing)
    {
        if (userName.Length == 0)
            return _localizer["UsernameIsRequired"];

        // SuperAdmin is never assignable.
        if (model.Role is not (ERole.Admin or ERole.Doctor or ERole.Receptionist))
            return _localizer["InvalidRole"];

        // Someone who only has the Users page cannot make or change admins, nor hand out
        // pages they do not have, nor edit (and so reset the password of) someone who has more.
        if (!_currentUser.IsAdminOrSuperAdmin)
        {
            if (model.Role == ERole.Admin || existing?.Role == ERole.Admin)
                return _localizer["NotAllowed"];

            var own = await _pageAccess.GetPageIds(_currentUser.UserId, _currentUser.Role, _currentUser.CompanyId);
            var current = existing?.UsersPages.Select(p => p.CompanyPage!.SystemPageId) ?? [];
            if (model.PageIds.Concat(current).Except(own).Any())
                return _localizer["NotAllowed"];
        }

        // Nobody can lock themselves out or change their own role.
        if (existing?.Id == _currentUser.UserId && (!model.IsActive || model.Role != existing.Role))
            return _localizer["NotAllowed"];

        if (model.BranchId is not null && !await _unitOfWork.Branches.Exists(b => b.Id == model.BranchId))
            return _localizer["BranchNotFound"];

        var normalized = _userManager.NormalizeName(userName);
        var id = existing?.Id ?? 0;
        if (await _userManager.Users.AnyAsync(u => u.NormalizedUserName == normalized && u.Id != id))
            return _localizer["UsernameExist"];

        return null;
    }

    private static void Apply(AppUser user, UserDto model, string userName)
    {
        user.UserName = userName;
        user.FullName = model.FullName?.Trim();
        user.Email = model.Email;
        user.PhoneNumber = model.PhoneNumber;
        user.IsActive = model.IsActive;
        user.Role = model.Role;
        user.BranchId = model.BranchId;
        user.Gender = model.Gender;
        user.Birthdate = model.Birthdate;
        user.Address = model.Address;
        user.Title = model.Role == ERole.Doctor ? model.Title : null;
        user.SpecialtyId = model.Role == ERole.Doctor ? model.SpecialtyId : null;
    }

    // The CompanyPage ids for the chosen pages. Pages the clinic does not have are dropped.
    private async Task<List<int>> CompanyPageIds(UserDto model)
        => model.Role == ERole.Admin
            ? []
            : await _unitOfWork.CompanyPages.SelectAll(p => p.IsActive && model.PageIds.Contains(p.SystemPageId), p => p.Id);

    private string Describe(IdentityResult result)
    {
        var error = result.Errors.First();
        var text = _localizer[error.Code];
        return text.ResourceNotFound ? error.Description : text.Value;
    }

    private static UserDto ToDto(AppUser user) => new()
    {
        Id = user.Id,
        UserName = user.UserName!,
        FullName = user.FullName,
        Email = user.Email,
        PhoneNumber = user.PhoneNumber,
        IsActive = user.IsActive,
        Role = user.Role,
        BranchId = user.BranchId,
        PageIds = user.UsersPages.Where(p => p.CompanyPage is { IsActive: true }).Select(p => p.CompanyPage!.SystemPageId).ToList(),
        Gender = user.Gender,
        Birthdate = user.Birthdate,
        Address = user.Address,
        Title = user.Title,
        SpecialtyId = user.SpecialtyId
    };
}
