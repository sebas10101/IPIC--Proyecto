using IPIC.Application.DTOs;
using IPIC.Application.Incidents.GetIncident;
using IPIC.Application.Incidents.ListIncidents;
using IPIC.Application.Incidents.ResolveIncident;
using IPIC.Domain.Rules;
using IPIC.WebAPI.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IPIC.WebAPI.Controllers;

[ApiController]
[Route("api/v1/incidents")]
[Authorize(Roles = RoleNames.Staff)]
public sealed class IncidentsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] string? type,
        [FromQuery] string? status, [FromQuery] Guid? studentId, [FromQuery] string? specialty, CancellationToken ct) =>
        Ok(await sender.Send(new ListIncidentsQuery(from, to, type, status, studentId, specialty), ct));

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(string id, CancellationToken ct) =>
        Ok(await sender.Send(new GetIncidentQuery(id), ct));

    [HttpPost("{id}/resolve")]
    [Authorize(Roles = RoleNames.Operators)]
    public async Task<IActionResult> Resolve(string id, [FromBody] ResolveIncidentRequest? request, CancellationToken ct) =>
        Ok(await sender.Send(new ResolveIncidentCommand(id, User.Username(), request?.Note), ct));
}
