using IPIC.Application.Abstractions;
using IPIC.Application.DTOs;
using IPIC.Domain.Entities;
using IPIC.Domain.Rules;

namespace IPIC.Application.Incidents.Detection;

/// <summary>Alumno activo sin movimientos en un día con actividad escolar.</summary>
public sealed class AbsenceRule(ISchoolClock clock) : IIncidentRule
{
    public IEnumerable<IncidentDto> Evaluate(IncidentDetectionContext context)
    {
        for (var day = context.From; day <= context.To && day <= context.Today; day = day.AddDays(1))
        {
            if (SchoolCalendar.IsWeekend(day)) continue;
            if (day == context.Today && !clock.IsPastAbsenceCutoff()) continue;

            // Un día sin movimientos de nadie se considera sin actividad escolar (feriado, etc.).
            if (!context.ByDay.TryGetValue(day, out var dayMap) || dayMap.Count == 0) continue;

            foreach (var student in context.Students.Where(s => s.Status == StudentStatus.Activo))
            {
                if (dayMap.ContainsKey(student.StudentId)) continue;

                yield return IncidentFactory.Create(student, $"AUS-{student.Matricula}-{day:yyyyMMdd}",
                    IncidentTypes.Absence, IncidentSeverities.Low, day,
                    "Sin registros de entrada ni salida en el día.");
            }
        }
    }
}
