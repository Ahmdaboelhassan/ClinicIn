using ClinicIn.Attributes;
using ClinicIn.Domain.Enums;
using ClinicIn.Services.DTOs;
using ClinicIn.Services.Services.Shared;
using Microsoft.AspNetCore.Mvc;

namespace ClinicIn.Controllers.v1;

[HasPermission(ERole.SuperAdmin)]
public class SystemPagesController : ApiController
{
    private readonly ISystemPagesService _service;
    public SystemPagesController(ISystemPagesService service) => _service = service;

    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll() => Respond(await _service.GetAll());

    [HttpPut("Update")]
    public async Task<IActionResult> Update(SystemPageDto model) => Respond(await _service.Update(model));
}
