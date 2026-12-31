using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace ClinicIn.Services.Auth;

public interface IStaffUserAppService : IApplicationService
{
    Task<List<StaffUserDto>> GetListAsync();
    Task<StaffUserDto> CreateAsync(CreateUpdateStaffUserDto input);
    Task<StaffUserDto> UpdateAsync(Guid id, CreateUpdateStaffUserDto input);
    Task DeleteAsync(Guid id);
}
