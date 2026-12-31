using Microsoft.AspNetCore.Http;
using ClinicIn.Domain.Entities.AUTH;
using ClinicIn.Domain.Entities.SH;
using ClinicIn.Domain.IRepositories;
using ClinicIn.Services.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace ClinicIn.Services.Services.Shared;

public interface ICompaniesService
{
    Task<ResultResponse<List<CompanyDto>>> GetAll();
    Task<ResultResponse<CompanyDto>> Get(int id);
    Task<ResultResponse<List<SelectListItem>>> GetAllSelectList();
    Task<ResultResponse<int>> Create(CompanyDto model);
    Task<ResultResponse<int>> Edit(CompanyDto model);
    Task<ResultResponse> Delete(int id);
}

// Super admin only. CompanyPages are read across companies here, hence IgnoreQueryFilters.
public class CompaniesService : ICompaniesService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStringLocalizer _localizer;

    public CompaniesService(IUnitOfWork unitOfWork, IStringLocalizer localizer)
    {
        _unitOfWork = unitOfWork;
        _localizer = localizer;
    }

    private IQueryable<CompanyPage> AllPages => _unitOfWork.CompanyPages.AsQueryable().IgnoreQueryFilters();

    public async Task<ResultResponse<List<CompanyDto>>> GetAll()
    {
        var companies = await _unitOfWork.Companies.GetAll(c => true);
        var pages = await AllPages.Where(p => p.IsActive).ToListAsync();
        return ResultFactory.Success(companies.OrderBy(c => c.Code)
            .Select(c => ToDto(c, pages.Where(p => p.CompanyId == c.Id))).ToList());
    }

    public async Task<ResultResponse<CompanyDto>> Get(int id)
    {
        var company = await _unitOfWork.Companies.Get(id);
        if (company is null)
            return ResultFactory.Error<CompanyDto>(_localizer["CompanyNotFound"], statusCode: StatusCodes.Status404NotFound);

        var pages = await AllPages.Where(p => p.CompanyId == id && p.IsActive).ToListAsync();
        return ResultFactory.Success(ToDto(company, pages));
    }

    public async Task<ResultResponse<List<SelectListItem>>> GetAllSelectList()
        => ResultFactory.Success(await _unitOfWork.Companies.SelectAll(c => true,
            c => new SelectListItem { Value = c.Id, Text = c.Name }));

    public async Task<ResultResponse<int>> Create(CompanyDto model)
    {
        var error = await Validate(model, 0);
        if (error is not null)
            return ResultFactory.Error<int>(error);

        var codes = _unitOfWork.Companies.AsQueryable().IgnoreQueryFilters();
        var company = new Company { Code = (await codes.MaxAsync(c => (int?)c.Code) ?? 0) + 1 };
        Apply(company, model);
        await _unitOfWork.Companies.AddAsync(company);

        foreach (var pageId in await ValidPageIds(model))
            await _unitOfWork.CompanyPages.AddAsync(new CompanyPage { Company = company, SystemPageId = pageId, IsActive = true });

        await _unitOfWork.Branches.AddAsync(new Branch { Company = company, Code = 1, Name = "Main", NameEn = "Main", IsActive = true });
        await _unitOfWork.SaveChangesAsync();

        return ResultFactory.Success(company.Id);
    }

    public async Task<ResultResponse<int>> Edit(CompanyDto model)
    {
        var company = await _unitOfWork.Companies.Get(model.Id);
        if (company is null)
            return ResultFactory.Error<int>(_localizer["CompanyNotFound"], statusCode: StatusCodes.Status404NotFound);

        var error = await Validate(model, company.Id);
        if (error is not null)
            return ResultFactory.Error<int>(error);

        Apply(company, model);

        // Removed pages are switched off rather than deleted, so users keep their
        // ticks if the page is given back.
        var wanted = await ValidPageIds(model);
        var existing = await AllPages.Where(p => p.CompanyId == company.Id).ToListAsync();
        foreach (var page in existing)
            page.IsActive = wanted.Contains(page.SystemPageId);
        foreach (var pageId in wanted.Except(existing.Select(p => p.SystemPageId)))
            await _unitOfWork.CompanyPages.AddAsync(new CompanyPage { CompanyId = company.Id, SystemPageId = pageId, IsActive = true });

        await _unitOfWork.SaveChangesAsync();
        return ResultFactory.Success(company.Id);
    }

    public async Task<ResultResponse> Delete(int id)
    {
        var company = await _unitOfWork.Companies.Get(id);
        if (company is null)
            return ResultFactory.Error(_localizer["CompanyNotFound"], statusCode: StatusCodes.Status404NotFound);

        // The company of the super admin cannot be removed.
        if (company.TenantCode.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            return ResultFactory.Error(_localizer["NotAllowed"], statusCode: StatusCodes.Status403Forbidden);

        _unitOfWork.Companies.Delete(company);
        await _unitOfWork.SaveChangesAsync();
        return ResultFactory.Success();
    }

    private async Task<string?> Validate(CompanyDto model, int id)
    {
        var code = model.TenantCode.Trim();
        if (await _unitOfWork.Companies.Exists(c => c.TenantCode == code && c.Id != id))
            return _localizer["TenantCodeExist"];

        // Login looks the host company up by this code, so it must not move.
        var host = await _unitOfWork.Companies.Get(c => c.Id == id && c.TenantCode == "Admin");
        if (host is not null && (!model.IsActive || !code.Equals("Admin", StringComparison.OrdinalIgnoreCase)))
            return _localizer["NotAllowed"];

        return null;
    }

    private Task<List<int>> ValidPageIds(CompanyDto model)
        => _unitOfWork.SystemPages.SelectAll(p => model.PageIds.Contains(p.Id), p => p.Id);

    private static void Apply(Company company, CompanyDto model)
    {
        company.Name = model.Name.Trim();
        company.NameEn = model.NameEn;
        company.TenantCode = model.TenantCode.Trim();
        company.IsActive = model.IsActive;
        company.Description = model.Description;
        company.Phone = model.Phone;
        company.Telephone = model.Telephone;
        company.Address = model.Address;
        company.Logo = model.Logo;
    }

    private static CompanyDto ToDto(Company c, IEnumerable<CompanyPage> pages) => new()
    {
        Id = c.Id,
        Code = c.Code,
        Name = c.Name,
        NameEn = c.NameEn,
        TenantCode = c.TenantCode,
        IsActive = c.IsActive,
        Description = c.Description,
        Phone = c.Phone,
        Telephone = c.Telephone,
        Address = c.Address,
        Logo = c.Logo,
        PageIds = pages.Select(p => p.SystemPageId).ToList()
    };
}
