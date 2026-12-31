using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace ClinicIn.Services.Auth;

/* Signing in and refreshing tokens is done by OpenIddict (/connect/token).
 * This service tells the signed in user what they are allowed to open.
 */
public interface IAuthAppService : IApplicationService
{
    Task<UserAccessDto> GetMyAccessAsync();

    /* Super admin only: the clinics that can be opened. */
    Task<List<ClinicDto>> GetClinicsAsync();
}
