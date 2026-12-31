using Microsoft.AspNetCore.Http;
using ClinicIn.Domain.IRepositories;
using ClinicIn.Services.DTOs;
using Microsoft.Extensions.Localization;

namespace ClinicIn.Services.Services.Shared;

public interface ISystemPagesService
{
    Task<ResultResponse<List<SystemPageDto>>> GetAll();
    Task<ResultResponse<int>> Update(SystemPageDto model);
}

// Super admin only. Pages are global; the rows are created from ESystemPages at startup.
public class SystemPagesService : ISystemPagesService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStringLocalizer _localizer;

    public SystemPagesService(IUnitOfWork unitOfWork, IStringLocalizer localizer)
    {
        _unitOfWork = unitOfWork;
        _localizer = localizer;
    }

    public async Task<ResultResponse<List<SystemPageDto>>> GetAll()
        => ResultFactory.Success((await _unitOfWork.SystemPages.SelectAll(p => true,
            p => new SystemPageDto { Id = p.Id, Name = p.Name, IsActive = p.IsActive })).OrderBy(p => p.Id).ToList());

    public async Task<ResultResponse<int>> Update(SystemPageDto model)
    {
        var page = await _unitOfWork.SystemPages.Get(model.Id);
        if (page is null)
            return ResultFactory.Error<int>(_localizer["PageNotFound"], statusCode: StatusCodes.Status404NotFound);

        page.Name = model.Name.Trim();
        page.IsActive = model.IsActive;
        await _unitOfWork.SaveChangesAsync();
        return ResultFactory.Success(page.Id);
    }
}
