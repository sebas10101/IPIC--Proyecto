using IPIC.Application.Abstractions;
using IPIC.Application.Common;
using IPIC.Application.Incidents.Detection;
using IPIC.Application.DTOs;
using IPIC.Domain.Entities;
using IPIC.Domain.Repositories;
using IPIC.Domain.Rules;
using MediatR;

namespace IPIC.Application.Executive.GetExecutiveOverview;

/// <summary>Panel directivo: estado de cada alumno hoy, resumen por semestre y casos prioritarios.</summary>
public sealed class GetExecutiveOverviewHandler(
    IStudentRepository students,
    IAttendanceRepository attendance,
    IIncidentDetector incidents,
    ISchoolClock clock) : IRequestHandler<GetExecutiveOverviewQuery, ExecutiveOverviewDto>
{
    private const int PriorityLimit = 10;
    private const int IncidentWindowDays = 14;

    public async Task<ExecutiveOverviewDto> Handle(GetExecutiveOverviewQuery query, CancellationToken cancellationToken)
    {
        var today = clock.LocalToday;
        var active = (await students.GetAllAsync(cancellationToken))
            .Where(s => s.Status == StudentStatus.Activo)
            .OrderBy(s => s.Matricula)
            .ToList();

        var (fromUtc, toUtc) = clock.DayRangeUtc(today);
        var todayRecords = (await attendance.GetRangeAsync(fromUtc, toUtc, cancellationToken))
            .GroupBy(r => r.StudentId)
            .ToDictionary(g => g.Key, g => g.OrderBy(r => r.ScanDateTime).ToList());

        var pending = (await incidents.DetectAsync(today.AddDays(-(IncidentWindowDays - 1)), today, cancellationToken))
            .Where(i => i.Status == IncidentStatuses.Pending)
            .ToList();
        var withIncident = pending.Select(i => i.StudentId).ToHashSet();

        var rows = active
            .Select(s => ExecutiveStudentRow.Create(
                s, todayRecords.GetValueOrDefault(s.StudentId), withIncident.Contains(s.StudentId), clock))
            .ToList();

        var present = rows.Where(r => r.Present).ToList();

        return new ExecutiveOverviewDto
        {
            Date = today.ToString("yyyy-MM-dd"),
            HasData = todayRecords.Count > 0,
            Message = todayRecords.Count > 0 ? null : "No hay datos disponibles para el periodo consultado.",
            PunctualityPercent = present.Count == 0 ? null : Percentages.Of(present.Count(r => !r.Late), present.Count),
            CompleteRecordsPercent = present.Count == 0 ? null : Percentages.Of(present.Count(r => r.HasExit), present.Count),
            BySemester = BuildSemesters(rows, pending),
            Students = rows.Select(r => r.Dto).ToList(),
            Priority = BuildPriority(pending)
        };
    }

    private static List<SemesterOverviewDto> BuildSemesters(List<ExecutiveStudentRow> rows, List<IncidentDto> pending) =>
        Enumerable.Range(1, StudentRules.MaxSemester)
            .Select(semester => new SemesterOverviewDto
            {
                Semester = semester,
                Total = rows.Count(r => r.Dto.Semester == semester),
                Lates = rows.Count(r => r.Dto.Semester == semester && r.Late),
                Incidents = pending.Count(i => i.Semester == semester)
            })
            .ToList();

    private static List<PriorityCaseDto> BuildPriority(List<IncidentDto> pending) =>
        pending
            .OrderBy(i => IncidentSeverities.Order(i.Severity))
            .ThenByDescending(i => i.Date)
            .Take(PriorityLimit)
            .Select(i => new PriorityCaseDto
            {
                IncidentId = i.Id,
                Matricula = i.Matricula,
                StudentName = i.StudentName,
                Specialty = i.Specialty,
                Semester = i.Semester,
                Type = i.Type,
                Reason = i.Description,
                Level = i.Severity
            })
            .ToList();
}
