using IPIC.Application.Me.GetMyProfile;
using IPIC.Domain.Rules;
using IPIC.WebAPI.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IPIC.WebAPI.Controllers;

[ApiController]
[Route("api/v1/me")]
[Authorize(Roles = RoleNames.Alumno)]
public sealed class MeController(ISender sender) : ControllerBase
{
    [HttpGet("profile")]
    public async Task<IActionResult> Profile(CancellationToken ct) =>
        Ok(await sender.Send(new GetMyProfileQuery(User.StudentId(), User.Username()), ct));
}
