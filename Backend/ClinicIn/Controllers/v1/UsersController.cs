using ClinicIn.Attributes;
using ClinicIn.Domain.Enums;
using ClinicIn.Services.DTOs;
using ClinicIn.Services.Services.Auth;
using Microsoft.AspNetCore.Mvc;

namespace ClinicIn.Controllers.v1;

[HasPermission(ESystemPages.Users)]
public class UsersController : ApiController
{
    private readonly IUsersService _usersService;
    public UsersController(IUsersService usersService) => _usersService = usersService;

    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll() => Respond(await _usersService.GetAll());

    [HttpGet("Get/{id:int}")]
    public async Task<IActionResult> Get(int id) => Respond(await _usersService.Get(id));

    [HttpGet("GetAllCompanyPages")]
    public async Task<IActionResult> GetAllCompanyPages() => Respond(await _usersService.GetAllCompanyPages());

    [HttpPost("Create")]
    public async Task<IActionResult> Create(UserDto model) => Respond(await _usersService.Create(model));

    [HttpPut("Edit")]
    public async Task<IActionResult> Edit(UserDto model) => Respond(await _usersService.Edit(model));

    [HttpDelete("Delete/{id:int}")]
    public async Task<IActionResult> Delete(int id) => Respond(await _usersService.Delete(id));
}
