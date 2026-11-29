using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.AttendanceRecords.GetMyHistory;

public sealed record GetMyHistoryQuery(Guid StudentId, DateTime? From, DateTime? To)
    : IRequest<IReadOnlyList<AttendanceRecordDto>>;
