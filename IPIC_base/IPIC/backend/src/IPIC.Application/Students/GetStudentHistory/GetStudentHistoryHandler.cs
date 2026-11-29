using IPIC.Application.Abstractions;
using IPIC.Application.AttendanceRecords.Shared;
using IPIC.Application.Common;
using IPIC.Application.Students.Shared;
using IPIC.Application.DTOs;
using IPIC.Domain.Entities;
using IPIC.Domain.Repositories;
using IPIC.Domain.Rules;
using MediatR;

namespace IPIC.Application.Students.GetStudentHistory;

/// <summary>Historia 09: historial completo con mensajes.</summary>
public sealed class GetStudentHistoryHandler(
    IStudentRepository students, IAttendanceRepository attendance, ISchoolClock clock)
    : IRequestHandler<GetStudentHistoryQuery, StudentHistoryDto>
{
    public async Task<StudentHistoryDto> Handle(GetStudentHistoryQuery query, CancellationToken cancellationToken)
    {
        var student = await students.GetByIdAsync(query.StudentId, cancellationToken)
            ?? throw new BusinessException("No se encontró el alumno.", 404);

        var typeFilter = string.IsNullOrWhiteSpace(query.Type) ? null : MovementTypes.Parse(query.Type);
        var (fromUtc, toUtc) = AttendanceDateRange.Resolve(clock, query.From, query.To);
        var records = await attendance.GetByStudentAsync(query.StudentId, fromUtc, toUtc, cancellationToken);

        var items = records
            .Where(r => typeFilter is null || r.Type == typeFilter)
            .OrderByDescending(r => r.ScanDateTime)
            .Select(r => r.ToDto(student, clock))
            .ToList();

        return new StudentHistoryDto
        {
            Student = student.ToDto(new Dictionary<Guid, Attendance>()),
            From = DateOnly.FromDateTime(clock.ToLocal(fromUtc)).ToString("yyyy-MM-dd"),
            To = DateOnly.FromDateTime(clock.ToLocal(toUtc.AddSeconds(-1))).ToString("yyyy-MM-dd"),
            Total = items.Count,
            Message = items.Count == 0 ? "No existen movimientos para mostrar en el periodo consultado." : null,
            Items = items
        };
    }
}
