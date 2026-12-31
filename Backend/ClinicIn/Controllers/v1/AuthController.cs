using ClinicIn.Attributes;
using ClinicIn.Domain.Enums;
using ClinicIn.Services.DTOs;
using ClinicIn.Services.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicIn.Controllers.v1;

public class AuthController : ApiController
{
    private readonly IAuthService _authService;
    public AuthController(IAuthService authService) => _authService = authService;

    [AllowAnonymous]
    [HttpPost("Login")]
    public async Task<IActionResult> Login(LoginReq model) => Respond(await _authService.Login(model));

    [HasPermission(ERole.SuperAdmin)]
    [HttpPost("SelectCompany")]
    public async Task<IActionResult> SelectCompany(SelectCompanyReq model) => Respond(await _authService.SelectCompany(model));

    [HttpGet("Me")]
    public async Task<IActionResult> Me() => Respond(await _authService.Me());

    [AllowAnonymous]
    [HttpGet("CompanyByCode/{code}")]
    public async Task<IActionResult> CompanyByCode(string code) => Respond(await _authService.GetCompanyByCode(code));
}
