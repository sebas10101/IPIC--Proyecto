using IPIC.Application.AttendanceRecords.GetMyHistory;
using IPIC.Domain.Rules;
using IPIC.WebAPI.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IPIC.WebAPI.Controllers;

[ApiController]
[Route("api/v1/attendance")]
public sealed class AttendanceController(ISender sender) : ControllerBase
{
    // Historia 03: el estudiante consulta únicamente su propio historial.
    [HttpGet("my-history")]
    [Authorize(Roles = RoleNames.Alumno)]
    public async Task<IActionResult> GetMyHistory([FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken ct) =>
        Ok(await sender.Send(new GetMyHistoryQuery(User.StudentId(), from, to), ct));
}
