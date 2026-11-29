using IPIC.Application.Auth.Login;
using IPIC.Application.Auth.Logout;
using IPIC.Application.Auth.RegisterStudent;
using IPIC.WebAPI.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IPIC.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(ISender sender) : ControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterStudentCommand command, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, await sender.Send(command, ct));

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken ct) =>
        Ok(await sender.Send(command, ct));

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout(CancellationToken ct) =>
        Ok(await sender.Send(new LogoutCommand(User.TokenId(), User.TokenExpiry()), ct));
}
