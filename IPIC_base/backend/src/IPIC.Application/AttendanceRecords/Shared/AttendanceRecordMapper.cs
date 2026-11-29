using IPIC.Application.Abstractions;
using IPIC.Application.DTOs;
using IPIC.Domain.Entities;

namespace IPIC.Application.AttendanceRecords.Shared;

internal static class AttendanceRecordMapper
{
    public static AttendanceRecordDto ToDto(this Attendance record, Student? student, ISchoolClock clock)
    {
        var local = clock.ToLocal(record.ScanDateTime);

        return new AttendanceRecordDto
        {
            StudentId = record.StudentId,
            StudentName = student?.FullName ?? "Desconocido",
            Matricula = student?.Matricula,
            Type = record.Type.ToString(),
            ScanDateTime = record.ScanDateTime,
            Source = record.Source.ToString(),
            Note = record.Note,
            RegisteredBy = record.RegisteredBy,
            LocalDate = local.ToString("yyyy-MM-dd"),
            LocalTime = local.ToString("HH:mm:ss"),
            IsLate = record.Type == AttendanceType.Entry ? clock.IsLate(record.ScanDateTime) : null
        };
    }
}
