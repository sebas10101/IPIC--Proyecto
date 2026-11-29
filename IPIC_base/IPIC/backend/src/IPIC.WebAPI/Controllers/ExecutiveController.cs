using IPIC.Application.Executive.GetExecutiveOverview;
using IPIC.Domain.Rules;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IPIC.WebAPI.Controllers;

[ApiController]
[Route("api/v1/executive")]
[Authorize(Roles = RoleNames.Directivo)]
public sealed class ExecutiveController(ISender sender) : ControllerBase
{
    [HttpGet("overview")]
    public async Task<IActionResult> Overview(CancellationToken ct) =>
        Ok(await sender.Send(new GetExecutiveOverviewQuery(), ct));
}
