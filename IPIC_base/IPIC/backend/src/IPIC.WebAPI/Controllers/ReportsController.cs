using IPIC.Application.DTOs;
using IPIC.Application.Reports.ExportAttendanceReport;
using IPIC.Application.Reports.GetAttendanceReport;
using IPIC.Application.Reports.GetIncidentReport;
using IPIC.Domain.Rules;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IPIC.WebAPI.Controllers;

[ApiController]
[Route("api/v1/reports")]
[Authorize(Roles = RoleNames.Management)]
public sealed class ReportsController(ISender sender) : ControllerBase
{
    [HttpGet("attendance")]
    public async Task<IActionResult> Attendance([FromQuery] ReportQuery query, CancellationToken ct) =>
        Ok(await sender.Send(new GetAttendanceReportQuery(query), ct));

    [HttpGet("attendance/export")]
    public async Task<IActionResult> ExportAttendance(
        [FromQuery] ReportQuery query, [FromQuery] string? format, CancellationToken ct) =>
        Download(await sender.Send(new ExportAttendanceReportQuery(query, format), ct));

    [HttpGet("incidents")]
    public async Task<IActionResult> Incidents([FromQuery] ReportQuery query, CancellationToken ct) =>
        Ok(await sender.Send(new GetIncidentReportQuery(query), ct));

    private FileContentResult Download(ReportFileDto file) => File(file.Content, file.ContentType, file.FileName);
}
