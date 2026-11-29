using IPIC.Application.DTOs;
using IPIC.Domain.Entities;
using IPIC.Domain.Rules;

namespace IPIC.Application.Students.Shared;

internal static class StudentMapper
{
    public static StudentDto ToDto(this Student student, IReadOnlyDictionary<Guid, Attendance> lastToday)
    {
        lastToday.TryGetValue(student.StudentId, out var last);

        return new StudentDto
        {
            StudentId = student.StudentId,
            Matricula = student.Matricula,
            FullName = student.FullName,
            Specialty = student.Specialty,
            Semester = student.Semester,
            Group = student.Group,
            Status = student.Status.ToString(),
            TodayState = last is null ? StudentDayStates.NoRecord
                : last.Type == AttendanceType.Entry ? StudentDayStates.Inside : StudentDayStates.Outside,
            LastMovement = last?.ScanDateTime
        };
    }
}
