using IPIC.Application.Abstractions;
using IPIC.Application.Common;
using IPIC.Application.DTOs;
using IPIC.Domain.Repositories;
using IPIC.Domain.Rules;

namespace IPIC.Application.Incidents.Detection;

/// <summary>
/// Historia 08: las incidencias no se guardan, se calculan a partir de los movimientos.
/// Solo se guarda quién y cuándo las marcó como atendidas.
/// </summary>
public sealed class IncidentDetector(
    IStudentRepository students,
    IAttendanceRepository attendance,
    IIncidentResolutionRepository resolutions,
    IEnumerable<IIncidentRule> rules,
    ISchoolClock clock,
    SchoolSettings settings) : IIncidentDetector
{
    public async Task<IReadOnlyList<IncidentDto>> DetectAsync(DateOnly from, DateOnly to, CancellationToken ct)
    {
        var today = clock.LocalToday;
        var allStudents = await students.GetAllAsync(ct);
        var resolved = (await resolutions.GetAllAsync(ct))
            .GroupBy(r => r.Key, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        // Los retardos frecuentes necesitan la ventana completa hacia atrás desde hoy.
        var windowStart = today.AddDays(-(settings.FrequentLateWindowDays - 1));
        var (fromUtc, _) = clock.DayRangeUtc(from < windowStart ? from : windowStart);
        var (_, toUtc) = clock.DayRangeUtc(to > today ? to : today);
        var records = await attendance.GetRangeAsync(fromUtc, toUtc, ct);

        var context = new IncidentDetectionContext(
            from, to, today, windowStart, allStudents, DailyMovements.Group(records, clock));

        var incidents = rules.SelectMany(rule => rule.Evaluate(context)).ToList();

        foreach (var incident in incidents)
        {
            if (!resolved.TryGetValue(incident.Id, out var resolution)) continue;

            incident.Status = IncidentStatuses.Attended;
            incident.ResolvedBy = resolution.ResolvedBy;
            incident.ResolvedAtUtc = resolution.ResolvedAtUtc;
            incident.Note = resolution.Note;
        }

        return incidents
            .OrderByDescending(i => i.Date)
            .ThenBy(i => i.Type)
            .ThenBy(i => i.Matricula)
            .ToList();
    }
}
