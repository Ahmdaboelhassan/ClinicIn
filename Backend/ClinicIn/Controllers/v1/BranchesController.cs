using ClinicIn.Attributes;
using ClinicIn.Domain.Enums;
using ClinicIn.Services.DTOs;
using ClinicIn.Services.Services.Shared;
using Microsoft.AspNetCore.Mvc;

namespace ClinicIn.Controllers.v1;

public class BranchesController : ApiController
{
    private readonly IBranchesService _branchesService;
    public BranchesController(IBranchesService branchesService) => _branchesService = branchesService;

    // Open to every signed in user, for drop downs.
    [HttpGet("GetAllSelectList")]
    public async Task<IActionResult> GetAllSelectList() => Respond(await _branchesService.GetAllSelectList());

    [HasPermission(ESystemPages.Branches)]
    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll() => Respond(await _branchesService.GetAll());

    [HasPermission(ESystemPages.Branches)]
    [HttpGet("Get/{id:int}")]
    public async Task<IActionResult> Get(int id) => Respond(await _branchesService.Get(id));

    [HasPermission(ESystemPages.Branches)]
    [HttpPost("Create")]
    public async Task<IActionResult> Create(BranchDto model) => Respond(await _branchesService.Create(model));

    [HasPermission(ESystemPages.Branches)]
    [HttpPut("Edit")]
    public async Task<IActionResult> Edit(BranchDto model) => Respond(await _branchesService.Edit(model));

    [HasPermission(ESystemPages.Branches)]
    [HttpDelete("Delete/{id:int}")]
    public async Task<IActionResult> Delete(int id) => Respond(await _branchesService.Delete(id));
}
