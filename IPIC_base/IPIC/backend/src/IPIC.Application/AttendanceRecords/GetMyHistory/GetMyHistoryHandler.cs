using IPIC.Application.Abstractions;
using IPIC.Application.AttendanceRecords.Shared;
using IPIC.Application.Common;
using IPIC.Application.DTOs;
using IPIC.Domain.Repositories;
using MediatR;

namespace IPIC.Application.AttendanceRecords.GetMyHistory;

public sealed class GetMyHistoryHandler(IAttendanceRepository attendance, IAttendanceRecordReader reader, ISchoolClock clock)
    : IRequestHandler<GetMyHistoryQuery, IReadOnlyList<AttendanceRecordDto>>
{
    public async Task<IReadOnlyList<AttendanceRecordDto>> Handle(GetMyHistoryQuery query, CancellationToken cancellationToken)
    {
        if (query.StudentId == Guid.Empty)
            throw new BusinessException("El usuario no tiene un alumno asociado.", 401);

        var (fromUtc, toUtc) = AttendanceDateRange.Resolve(clock, query.From, query.To);
        var records = await attendance.GetByStudentAsync(query.StudentId, fromUtc, toUtc, cancellationToken);

        return await reader.ToDtosAsync(records, cancellationToken);
    }
}
