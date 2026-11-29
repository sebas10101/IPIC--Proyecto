using IPIC.Application.DTOs;
using IPIC.Application.Students.GetStudentById;
using IPIC.Application.Students.GetStudentFilters;
using IPIC.Application.Students.GetStudentHistory;
using IPIC.Application.Students.GetStudentsBySemester;
using IPIC.Application.Students.SearchStudents;
using IPIC.Domain.Rules;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IPIC.WebAPI.Controllers;

[ApiController]
[Route("api/v1/students")]
[Authorize(Roles = RoleNames.Staff)]
public sealed class StudentsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] StudentSearchQuery query, CancellationToken ct) =>
        Ok(await sender.Send(new SearchStudentsQuery(query), ct));

    [HttpGet("filters")]
    public async Task<IActionResult> Filters(CancellationToken ct) =>
        Ok(await sender.Send(new GetStudentFiltersQuery(), ct));

    [HttpGet("by-semester")]
    public async Task<IActionResult> BySemester(
        [FromQuery] string? specialty, [FromQuery] string? status, [FromQuery] int? semester, CancellationToken ct) =>
        Ok(await sender.Send(new GetStudentsBySemesterQuery(specialty, status, semester), ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct) =>
        Ok(await sender.Send(new GetStudentByIdQuery(id), ct));

    [HttpGet("{id:guid}/history")]
    public async Task<IActionResult> History(
        Guid id, [FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] string? type, CancellationToken ct) =>
        Ok(await sender.Send(new GetStudentHistoryQuery(id, from, to, type), ct));
}
