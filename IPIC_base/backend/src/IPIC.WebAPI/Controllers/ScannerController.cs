using IPIC.Application.Scanner.GetReaderStatus;
using IPIC.Application.Scanner.SendHeartbeat;
using IPIC.Domain.Rules;
using IPIC.WebAPI.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IPIC.WebAPI.Controllers;

[ApiController]
[Route("api/v1/scanner")]
public sealed class ScannerController(ISender sender) : ControllerBase
{
    [HttpPost("heartbeat")]
    [Authorize(Roles = RoleNames.ScannerDevice)]
    public async Task<IActionResult> Heartbeat(CancellationToken ct) =>
        Ok(await sender.Send(new SendHeartbeatCommand(User.Username()), ct));

    [HttpGet("status")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Status(CancellationToken ct, [FromQuery] bool require = false) =>
        Ok(await sender.Send(new GetReaderStatusQuery(require), ct));
}
