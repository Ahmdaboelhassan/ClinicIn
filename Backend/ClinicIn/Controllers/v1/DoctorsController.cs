using ClinicIn.Attributes;
using ClinicIn.Domain.Enums;
using ClinicIn.Services.Services.Clinic;
using Microsoft.AspNetCore.Mvc;

namespace ClinicIn.Controllers.v1;

[HasPermission(ESystemPages.Doctors)]
public class DoctorsController : ApiController
{
    private readonly IDoctorsService _doctorsService;
    public DoctorsController(IDoctorsService doctorsService) => _doctorsService = doctorsService;

    [HttpGet("GetAllSelectList")]
    public async Task<IActionResult> GetAllSelectList() => Respond(await _doctorsService.GetAllSelectList());
}
