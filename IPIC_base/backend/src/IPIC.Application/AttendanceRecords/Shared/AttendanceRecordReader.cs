using IPIC.Application.Abstractions;
using IPIC.Application.DTOs;
using IPIC.Domain.Entities;
using IPIC.Domain.Repositories;

namespace IPIC.Application.AttendanceRecords.Shared;

public sealed class AttendanceRecordReader(IStudentRepository students, ISchoolClock clock) : IAttendanceRecordReader
{
    public async Task<IReadOnlyList<AttendanceRecordDto>> ToDtosAsync(IReadOnlyList<Attendance> records, CancellationToken ct)
    {
        var cache = new Dictionary<Guid, Student?>();
        var result = new List<AttendanceRecordDto>(records.Count);

        foreach (var record in records)
        {
            if (!cache.TryGetValue(record.StudentId, out var student))
            {
                student = await students.GetByIdAsync(record.StudentId, ct);
                cache[record.StudentId] = student;
            }

            result.Add(record.ToDto(student, clock));
        }

        return result;
    }
}
