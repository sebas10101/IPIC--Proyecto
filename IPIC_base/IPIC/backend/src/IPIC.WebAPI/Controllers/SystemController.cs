using IPIC.Application.SystemStatus.GetHealth;
using IPIC.Application.SystemStatus.SimulateDatabaseOutage;
using IPIC.Domain.Rules;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IPIC.WebAPI.Controllers;

[ApiController]
[Route("api/v1/system")]
public sealed class SystemController(ISender sender) : ControllerBase
{
    [HttpGet("health")]
    [AllowAnonymous]
    public async Task<IActionResult> Health(CancellationToken ct) =>
        Ok(await sender.Send(new GetHealthQuery(), ct));

    [HttpPost("simulate-db-outage")]
    [Authorize(Roles = RoleNames.Administrativo)]
    public async Task<IActionResult> SimulateOutage(CancellationToken ct, [FromQuery] bool down = true) =>
        Ok(await sender.Send(new SimulateDatabaseOutageCommand(down), ct));
}
