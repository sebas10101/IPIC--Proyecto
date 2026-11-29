using IPIC.Application.Abstractions;
using IPIC.Application.Common;
using IPIC.Application.DTOs;
using IPIC.Domain.Entities;
using IPIC.Domain.Rules;

namespace IPIC.Application.Incidents.Detection;

/// <summary>Movimiento fuera de horario, exceso de movimientos en el día o día sin salida.</summary>
public sealed class UnusualRecordRule(ISchoolClock clock, SchoolSettings settings) : IIncidentRule
{
    public IEnumerable<IncidentDto> Evaluate(IncidentDetectionContext context)
    {
        var studentById = context.Students.ToDictionary(s => s.StudentId);

        foreach (var day in context.ByDay.Keys.Where(d => d >= context.From && d <= context.To).OrderBy(d => d))
        {
            foreach (var (studentId, records) in context.ByDay[day])
            {
                if (!studentById.TryGetValue(studentId, out var student)) continue;

                foreach (var record in records.Where(r => clock.IsOutsideHours(r.ScanDateTime)))
                {
                    var time = clock.ToLocal(record.ScanDateTime).ToString("HH:mm");
                    yield return IncidentFactory.Create(student, $"INU-FH-{record.Id:N}",
                        IncidentTypes.Unusual, IncidentSeverities.High, day,
                        $"{MovementTypes.Label(record.Type)} registrada fuera de horario ({time}).");
                }

                if (records.Count > settings.MaxScansPerDay)
                {
                    yield return IncidentFactory.Create(student, $"INU-EXC-{student.Matricula}-{day:yyyyMMdd}",
                        IncidentTypes.Unusual, IncidentSeverities.High, day,
                        $"{records.Count} movimientos en un solo día (máximo esperado: {settings.MaxScansPerDay}).");
                }

                if (day < context.Today && records[^1].Type == AttendanceType.Entry)
                {
                    yield return IncidentFactory.Create(student, $"INU-SS-{student.Matricula}-{day:yyyyMMdd}",
                        IncidentTypes.Unusual, IncidentSeverities.Medium, day,
                        "El día terminó con una entrada sin salida registrada.");
                }
            }
        }
    }
}
