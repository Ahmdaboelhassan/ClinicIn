using ClinicIn.Attributes;
using ClinicIn.Domain.Enums;
using ClinicIn.Services.DTOs;
using ClinicIn.Services.Services.Clinic;
using Microsoft.AspNetCore.Mvc;

namespace ClinicIn.Controllers.v1;

[HasPermission(ESystemPages.Patients)]
public class PatientsController : ApiController
{
    private readonly IPatientsService _patientsService;
    public PatientsController(IPatientsService patientsService) => _patientsService = patientsService;

    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll() => Respond(await _patientsService.GetAll());

    [HttpGet("Get/{id:int}")]
    public async Task<IActionResult> Get(int id) => Respond(await _patientsService.Get(id));

    [HttpPost("Create")]
    public async Task<IActionResult> Create(PatientDto model) => Respond(await _patientsService.Create(model));

    [HttpPut("Edit")]
    public async Task<IActionResult> Edit(PatientDto model) => Respond(await _patientsService.Edit(model));

    [HttpDelete("Delete/{id:int}")]
    public async Task<IActionResult> Delete(int id) => Respond(await _patientsService.Delete(id));
}
