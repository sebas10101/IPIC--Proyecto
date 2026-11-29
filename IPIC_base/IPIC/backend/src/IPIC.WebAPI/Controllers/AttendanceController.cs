using IPIC.Application.AttendanceRecords.GetAttendanceByDay;
using IPIC.Application.AttendanceRecords.GetMyHistory;
using IPIC.Application.AttendanceRecords.GetStudentAttendance;
using IPIC.Application.AttendanceRecords.RegisterManualAttendance;
using IPIC.Application.AttendanceRecords.ValidateAttendance;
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
    // Escaneo del QR: registra Entrada o Salida.
    [HttpPost("validate")]
    [Authorize(Roles = RoleNames.QrValidators)]
    public async Task<IActionResult> ValidateQr([FromBody] ValidateAttendanceCommand command, CancellationToken ct) =>
        Ok(await sender.Send(command with { ActingRole = User.Role(), ActingUsername = User.Username() }, ct));

    [HttpGet("my-history")]
    [Authorize(Roles = RoleNames.Alumno)]
    public async Task<IActionResult> GetMyHistory([FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken ct) =>
        Ok(await sender.Send(new GetMyHistoryQuery(User.StudentId(), from, to), ct));

    [HttpGet("student/{studentId:guid}")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> GetStudentHistory(
        Guid studentId, [FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken ct) =>
        Ok(await sender.Send(new GetStudentAttendanceQuery(studentId, from, to), ct));

    [HttpGet("by-day")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> GetByDay([FromQuery] DateTime? date, CancellationToken ct) =>
        Ok(await sender.Send(new GetAttendanceByDayQuery(date), ct));

    [HttpPost("manual")]
    [Authorize(Roles = RoleNames.Operators)]
    public async Task<IActionResult> RegisterManual([FromBody] RegisterManualAttendanceCommand command, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created,
            await sender.Send(command with { RegisteredBy = User.Username() }, ct));
}
