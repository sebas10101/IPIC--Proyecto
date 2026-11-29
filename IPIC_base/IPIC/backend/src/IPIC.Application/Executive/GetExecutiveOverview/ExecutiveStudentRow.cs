using IPIC.Application.Abstractions;
using IPIC.Application.Common;
using IPIC.Application.DTOs;
using IPIC.Domain.Entities;
using IPIC.Domain.Rules;

namespace IPIC.Application.Executive.GetExecutiveOverview;

/// <summary>Situación de un alumno en el día para el panel directivo.</summary>
internal sealed record ExecutiveStudentRow(StudentDayStatusDto Dto, bool Present, bool Late, bool HasExit)
{
    public static ExecutiveStudentRow Create(Student student, List<Attendance>? records, bool hasIncident, ISchoolClock clock)
    {
        var present = records is { Count: > 0 };
        var late = present && DailyMovements.IsLateDay(records!, clock);

        var state = hasIncident ? StudentDayStates.Incident
            : !present ? StudentDayStates.NoRecord
            : late ? StudentDayStates.Late
            : records![^1].Type == AttendanceType.Entry ? StudentDayStates.Inside : StudentDayStates.Outside;

        var dto = new StudentDayStatusDto
        {
            StudentId = student.StudentId,
            Matricula = student.Matricula,
            FullName = student.FullName,
            Specialty = student.Specialty,
            Semester = student.Semester,
            State = state
        };

        return new ExecutiveStudentRow(dto, present, late, records?.Any(r => r.Type == AttendanceType.Exit) == true);
    }
}
