using IPIC.Application.Abstractions;
using IPIC.Application.Common;
using IPIC.Application.DTOs;
using IPIC.Domain.Entities;
using IPIC.Domain.Repositories;
using IPIC.Domain.Rules;

namespace IPIC.Application.Reports.Shared;

/// <summary>
/// Resumen, tendencia diaria, comparativos y detalle por alumno activo. Un "día escolar" es un día
/// hábil en el que alguien registró movimientos (mismo criterio que las ausencias de Incidencias).
/// </summary>
public sealed class AttendanceReportBuilder(
    IStudentRepository students, IAttendanceRepository attendance, ISchoolClock clock) : IAttendanceReportBuilder
{
    public async Task<AttendanceReportDto> BuildAsync(ReportQuery query, CancellationToken ct)
    {
        var period = ReportPeriod.Resolve(query, clock.LocalToday);
        var today = clock.LocalToday;
        var specialty = TextNormalizer.Normalize(query.Specialty);

        var selected = (await students.GetAllAsync(ct))
            .Where(s => s.Status == StudentStatus.Activo)
            .Where(s => specialty.Length == 0 || TextNormalizer.Normalize(s.Specialty) == specialty)
            .Where(s => query.Semester is null || s.Semester == query.Semester)
            .OrderBy(s => s.Matricula)
            .ToList();

        var (fromUtc, _) = clock.DayRangeUtc(period.From);
        var (_, toUtc) = clock.DayRangeUtc(period.To);

        // Se agrupan los movimientos de TODOS los alumnos para saber qué días hubo clases.
        var byDay = DailyMovements.Group(await attendance.GetRangeAsync(fromUtc, toUtc, ct), clock);

        var schoolDays = byDay.Keys
            .Where(d => d >= period.From && d <= period.To && d <= today)
            .Where(d => !SchoolCalendar.IsWeekend(d))
            .Where(d => d != today || clock.IsPastAbsenceCutoff())
            .OrderBy(d => d)
            .ToList();

        var rows = selected.Select(s => BuildStudentRow(s, byDay, schoolDays)).ToList();
        var presences = rows.Sum(r => r.DaysPresent);

        return new AttendanceReportDto
        {
            From = period.From.ToString("yyyy-MM-dd"),
            To = period.To.ToString("yyyy-MM-dd"),
            Specialty = string.IsNullOrWhiteSpace(query.Specialty) ? null : query.Specialty.Trim(),
            Semester = query.Semester,
            Message = BuildMessage(selected.Count, schoolDays.Count),
            Summary = new ReportSummaryDto
            {
                SchoolDays = schoolDays.Count,
                TotalStudents = selected.Count,
                Presences = presences,
                Lates = rows.Sum(r => r.Lates),
                Absences = rows.Sum(r => r.Absences),
                ManualRecords = rows.Sum(r => r.ManualRecords),
                AttendancePercent = Percentages.Of(presences, selected.Count * schoolDays.Count)
            },
            Daily = schoolDays.Select(day => BuildDay(day, selected, byDay[day])).ToList(),
            BySpecialty = Group(rows, r => r.Specialty, schoolDays.Count),
            BySemester = Group(rows, r => $"Semestre {r.Semester}", schoolDays.Count),
            Students = rows
        };
    }

    private StudentReportRowDto BuildStudentRow(
        Student student, Dictionary<DateOnly, Dictionary<Guid, List<Attendance>>> byDay, List<DateOnly> schoolDays)
    {
        var attended = schoolDays
            .Select(day => byDay[day].GetValueOrDefault(student.StudentId))
            .OfType<List<Attendance>>()
            .ToList();

        return new StudentReportRowDto
        {
            StudentId = student.StudentId,
            Matricula = student.Matricula,
            StudentName = student.FullName,
            Specialty = student.Specialty,
            Semester = student.Semester,
            DaysPresent = attended.Count,
            Lates = attended.Count(records => DailyMovements.IsLateDay(records, clock)),
            Absences = schoolDays.Count - attended.Count,
            ManualRecords = attended.Sum(CountManual),
            AttendancePercent = Percentages.Of(attended.Count, schoolDays.Count)
        };
    }

    private DailyReportDto BuildDay(DateOnly day, List<Student> selected, Dictionary<Guid, List<Attendance>> dayMap)
    {
        var attended = selected
            .Select(s => dayMap.GetValueOrDefault(s.StudentId))
            .OfType<List<Attendance>>()
            .ToList();

        return new DailyReportDto
        {
            Date = day.ToString("yyyy-MM-dd"),
            Present = attended.Count,
            Lates = attended.Count(records => DailyMovements.IsLateDay(records, clock)),
            Absences = selected.Count - attended.Count,
            ManualRecords = attended.Sum(CountManual)
        };
    }

    private static int CountManual(List<Attendance> records) => records.Count(r => r.Source == AttendanceSource.Manual);

    private static List<ReportGroupDto> Group(
        IEnumerable<StudentReportRowDto> rows, Func<StudentReportRowDto, string> key, int schoolDays) =>
        rows.GroupBy(key)
            .OrderBy(g => g.Key)
            .Select(g => new ReportGroupDto
            {
                Label = g.Key,
                Students = g.Count(),
                Presences = g.Sum(r => r.DaysPresent),
                Lates = g.Sum(r => r.Lates),
                Absences = g.Sum(r => r.Absences),
                AttendancePercent = Percentages.Of(g.Sum(r => r.DaysPresent), g.Count() * schoolDays)
            })
            .ToList();

    private static string? BuildMessage(int studentCount, int schoolDays) =>
        studentCount == 0 ? "No hay alumnos activos con los filtros indicados."
        : schoolDays == 0 ? "No hay datos de asistencia en el periodo consultado."
        : null;
}
