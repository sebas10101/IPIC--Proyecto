using IPIC.Application.Abstractions;
using IPIC.Application.AttendanceRecords.Shared;
using IPIC.Application.DTOs;
using IPIC.Domain.Repositories;
using MediatR;

namespace IPIC.Application.AttendanceRecords.GetStudentAttendance;

public sealed class GetStudentAttendanceHandler(IAttendanceRepository attendance, IAttendanceRecordReader reader, ISchoolClock clock)
    : IRequestHandler<GetStudentAttendanceQuery, IReadOnlyList<AttendanceRecordDto>>
{
    public async Task<IReadOnlyList<AttendanceRecordDto>> Handle(GetStudentAttendanceQuery query, CancellationToken cancellationToken)
    {
        var (fromUtc, toUtc) = AttendanceDateRange.Resolve(clock, query.From, query.To);
        var records = await attendance.GetByStudentAsync(query.StudentId, fromUtc, toUtc, cancellationToken);

        return await reader.ToDtosAsync(records, cancellationToken);
    }
}
