using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.AttendanceRecords.GetStudentAttendance;

public sealed record GetStudentAttendanceQuery(Guid StudentId, DateTime? From, DateTime? To)
    : IRequest<IReadOnlyList<AttendanceRecordDto>>;
