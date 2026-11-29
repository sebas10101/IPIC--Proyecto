using IPIC.Application.Abstractions;
using IPIC.Application.Incidents.Detection;
using IPIC.Application.Reports.Shared;
using IPIC.Application.DTOs;
using IPIC.Domain.Rules;
using MediatR;

namespace IPIC.Application.Reports.GetIncidentReport;

/// <summary>Totales, atendidas y pendientes, distribución por tipo y severidad y alumnos con más incidencias.</summary>
public sealed class GetIncidentReportHandler(IIncidentDetector detector, ISchoolClock clock)
    : IRequestHandler<GetIncidentReportQuery, IncidentReportDto>
{
    private const int TopStudentsCount = 5;

    public async Task<IncidentReportDto> Handle(GetIncidentReportQuery query, CancellationToken cancellationToken)
    {
        var filters = query.Filters;
        var period = ReportPeriod.Resolve(filters, clock.LocalToday);
        var specialty = TextNormalizer.Normalize(filters.Specialty);

        var items = (await detector.DetectAsync(period.From, period.To, cancellationToken))
            .Where(i => specialty.Length == 0 || TextNormalizer.Normalize(i.Specialty) == specialty)
            .Where(i => filters.Semester is null || i.Semester == filters.Semester)
            .ToList();

        return new IncidentReportDto
        {
            From = period.From.ToString("yyyy-MM-dd"),
            To = period.To.ToString("yyyy-MM-dd"),
            Specialty = string.IsNullOrWhiteSpace(filters.Specialty) ? null : filters.Specialty.Trim(),
            Semester = filters.Semester,
            Message = items.Count == 0 ? "No hay incidencias en el periodo consultado." : null,
            Total = items.Count,
            Pending = items.Count(i => i.Status == IncidentStatuses.Pending),
            Attended = items.Count(i => i.Status == IncidentStatuses.Attended),
            ByType = CountBy(items, i => i.Type),
            BySeverity = CountBy(items, i => i.Severity),
            TopStudents = items
                .GroupBy(i => new { i.StudentId, i.Matricula, i.StudentName, i.Specialty })
                .Select(g => new StudentIncidentCountDto
                {
                    Matricula = g.Key.Matricula,
                    StudentName = g.Key.StudentName,
                    Specialty = g.Key.Specialty,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .ThenBy(x => x.Matricula)
                .Take(TopStudentsCount)
                .ToList()
        };
    }

    private static List<CountByLabelDto> CountBy(IEnumerable<IncidentDto> items, Func<IncidentDto, string> key) =>
        items.GroupBy(key)
            .OrderByDescending(g => g.Count())
            .ThenBy(g => g.Key)
            .Select(g => new CountByLabelDto { Label = g.Key, Count = g.Count() })
            .ToList();
}
