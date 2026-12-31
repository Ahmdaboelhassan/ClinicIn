using Microsoft.AspNetCore.Http;
using ClinicIn.Domain.Entities.SH;
using ClinicIn.Domain.IRepositories;
using ClinicIn.Services.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace ClinicIn.Services.Services.Shared;

public interface IBranchesService
{
    Task<ResultResponse<List<BranchDto>>> GetAll();
    Task<ResultResponse<BranchDto>> Get(int id);
    Task<ResultResponse<List<SelectListItem>>> GetAllSelectList();
    Task<ResultResponse<int>> Create(BranchDto model);
    Task<ResultResponse<int>> Edit(BranchDto model);
    Task<ResultResponse> Delete(int id);
}

public class BranchesService : IBranchesService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStringLocalizer _localizer;

    public BranchesService(IUnitOfWork unitOfWork, IStringLocalizer localizer)
    {
        _unitOfWork = unitOfWork;
        _localizer = localizer;
    }

    public async Task<ResultResponse<List<BranchDto>>> GetAll()
        => ResultFactory.Success((await _unitOfWork.Branches.GetAll(b => true)).OrderBy(b => b.Code).Select(ToDto).ToList());

    public async Task<ResultResponse<BranchDto>> Get(int id)
    {
        var branch = await _unitOfWork.Branches.Get(id);
        return branch is null
            ? ResultFactory.Error<BranchDto>(_localizer["BranchNotFound"], statusCode: StatusCodes.Status404NotFound)
            : ResultFactory.Success(ToDto(branch));
    }

    public async Task<ResultResponse<List<SelectListItem>>> GetAllSelectList()
        => ResultFactory.Success(await _unitOfWork.Branches.SelectAll(b => b.IsActive,
            b => new SelectListItem { Value = b.Id, Text = b.Name }));

    public async Task<ResultResponse<int>> Create(BranchDto model)
    {
        var last = await _unitOfWork.Branches.AsQueryable().MaxAsync(b => (int?)b.Code);
        var branch = new Branch { Code = (last ?? 0) + 1 };
        Apply(branch, model);
        await _unitOfWork.Branches.AddAsync(branch);
        await _unitOfWork.SaveChangesAsync();
        return ResultFactory.Success(branch.Id);
    }

    public async Task<ResultResponse<int>> Edit(BranchDto model)
    {
        var branch = await _unitOfWork.Branches.Get(model.Id);
        if (branch is null)
            return ResultFactory.Error<int>(_localizer["BranchNotFound"], statusCode: StatusCodes.Status404NotFound);

        Apply(branch, model);
        await _unitOfWork.SaveChangesAsync();
        return ResultFactory.Success(branch.Id);
    }

    public async Task<ResultResponse> Delete(int id)
    {
        var branch = await _unitOfWork.Branches.Get(id);
        if (branch is null)
            return ResultFactory.Error(_localizer["BranchNotFound"], statusCode: StatusCodes.Status404NotFound);

        _unitOfWork.Branches.Delete(branch);
        await _unitOfWork.SaveChangesAsync();
        return ResultFactory.Success();
    }

    private static void Apply(Branch branch, BranchDto model)
    {
        branch.Name = model.Name.Trim();
        branch.NameEn = model.NameEn;
        branch.IsActive = model.IsActive;
        branch.Description = model.Description;
        branch.Address = model.Address;
        branch.Manager = model.Manager;
        branch.Phone = model.Phone;
        branch.Telephone = model.Telephone;
    }

    private static BranchDto ToDto(Branch b) => new()
    {
        Id = b.Id,
        Code = b.Code,
        Name = b.Name,
        NameEn = b.NameEn,
        IsActive = b.IsActive,
        Description = b.Description,
        Address = b.Address,
        Manager = b.Manager,
        Phone = b.Phone,
        Telephone = b.Telephone
    };
}
