using Asp.Versioning;
using ClinicIn.Services.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicIn.Controllers.v1;

[ApiController]
[ApiVersion(1)]
[Authorize]
[Route("api/v{version:apiVersion}/[controller]")]
public abstract class ApiController : ControllerBase
{
    protected IActionResult Respond(ResultResponse result)
        => StatusCode(result.StatusCode, (object)result);
}
