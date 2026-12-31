using ClinicIn.Attributes;
using ClinicIn.Domain.Enums;
using ClinicIn.Services.DTOs;
using ClinicIn.Services.Services.Shared;
using Microsoft.AspNetCore.Mvc;

namespace ClinicIn.Controllers.v1;

[HasPermission(ERole.SuperAdmin)]
public class CompaniesController : ApiController
{
    private readonly ICompaniesService _companiesService;
    public CompaniesController(ICompaniesService companiesService) => _companiesService = companiesService;

    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll() => Respond(await _companiesService.GetAll());

    [HttpGet("Get/{id:int}")]
    public async Task<IActionResult> Get(int id) => Respond(await _companiesService.Get(id));

    [HttpGet("GetAllSelectList")]
    public async Task<IActionResult> GetAllSelectList() => Respond(await _companiesService.GetAllSelectList());

    [HttpPost("Create")]
    public async Task<IActionResult> Create(CompanyDto model) => Respond(await _companiesService.Create(model));

    [HttpPut("Edit")]
    public async Task<IActionResult> Edit(CompanyDto model) => Respond(await _companiesService.Edit(model));

    [HttpDelete("Delete/{id:int}")]
    public async Task<IActionResult> Delete(int id) => Respond(await _companiesService.Delete(id));
}
