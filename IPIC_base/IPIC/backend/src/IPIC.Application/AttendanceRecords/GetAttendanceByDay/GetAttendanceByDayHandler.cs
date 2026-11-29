using IPIC.Application.Abstractions;
using IPIC.Application.AttendanceRecords.Shared;
using IPIC.Application.DTOs;
using IPIC.Domain.Repositories;
using MediatR;

namespace IPIC.Application.AttendanceRecords.GetAttendanceByDay;

public sealed class GetAttendanceByDayHandler(IAttendanceRepository attendance, IAttendanceRecordReader reader, ISchoolClock clock)
    : IRequestHandler<GetAttendanceByDayQuery, IReadOnlyList<AttendanceRecordDto>>
{
    public async Task<IReadOnlyList<AttendanceRecordDto>> Handle(GetAttendanceByDayQuery query, CancellationToken cancellationToken)
    {
        var day = query.Date.HasValue ? DateOnly.FromDateTime(query.Date.Value) : clock.LocalToday;
        var (fromUtc, toUtc) = clock.DayRangeUtc(day);
        var records = await attendance.GetRangeAsync(fromUtc, toUtc, cancellationToken);

        return await reader.ToDtosAsync(records, cancellationToken);
    }
}
