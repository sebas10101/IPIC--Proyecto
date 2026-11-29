using IPIC.Application.Abstractions;
using IPIC.Application.Common;
using IPIC.Application.DTOs;
using IPIC.Domain.Entities;
using IPIC.Domain.Rules;

namespace IPIC.Application.Incidents.Detection;

/// <summary>N o más retardos dentro de la ventana de días.</summary>
public sealed class FrequentLateRule(ISchoolClock clock, SchoolSettings settings) : IIncidentRule
{
    public IEnumerable<IncidentDto> Evaluate(IncidentDetectionContext context)
    {
        foreach (var student in context.Students.Where(s => s.Status == StudentStatus.Activo))
        {
            var lateDays = new List<DateOnly>();

            for (var day = context.LateWindowStart; day <= context.Today; day = day.AddDays(1))
            {
                if (context.ByDay.TryGetValue(day, out var dayMap) &&
                    dayMap.TryGetValue(student.StudentId, out var records) &&
                    DailyMovements.IsLateDay(records, clock))
                {
                    lateDays.Add(day);
                }
            }

            if (lateDays.Count < settings.FrequentLateThreshold) continue;

            var latest = lateDays.Max();
            if (latest < context.From || latest > context.To) continue;

            var severity = lateDays.Count >= settings.FrequentLateThreshold * 2
                ? IncidentSeverities.High
                : IncidentSeverities.Medium;

            yield return IncidentFactory.Create(student, $"RET-{student.Matricula}-{latest:yyyyMMdd}",
                IncidentTypes.FrequentLate, severity, latest,
                $"{lateDays.Count} retardos en los últimos {settings.FrequentLateWindowDays} días.");
        }
    }
}
