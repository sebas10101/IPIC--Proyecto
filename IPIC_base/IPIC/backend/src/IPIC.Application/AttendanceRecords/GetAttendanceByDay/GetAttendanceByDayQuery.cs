using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.AttendanceRecords.GetAttendanceByDay;

/// <param name="Date">Sin fecha: hoy.</param>
public sealed record GetAttendanceByDayQuery(DateTime? Date) : IRequest<IReadOnlyList<AttendanceRecordDto>>;
