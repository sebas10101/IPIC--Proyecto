using IPIC.Application.Abstractions;
using IPIC.Application.AttendanceRecords.Shared;
using IPIC.Application.Common;
using IPIC.Application.DTOs;
using IPIC.Domain.Entities;
using IPIC.Domain.Repositories;
using IPIC.Domain.Rules;
using MediatR;

namespace IPIC.Application.AttendanceRecords.RegisterManualAttendance;

/// <summary>Registro manual por personal autorizado (cuando falla el lector o se olvidó el QR).</summary>
public sealed class RegisterManualAttendanceHandler(
    IAttendanceRepository attendance,
    IStudentRepository students,
    IUnidadDeTrabajo unitOfWork,
    ISchoolClock clock) : IRequestHandler<RegisterManualAttendanceCommand, AttendanceRecordDto>
{
    private const int MaxDaysBack = 30;

    public async Task<AttendanceRecordDto> Handle(RegisterManualAttendanceCommand command, CancellationToken cancellationToken)
    {
        var student = command.StudentId.GetValueOrDefault() != Guid.Empty
            ? await students.GetByIdAsync(command.StudentId!.Value, cancellationToken)
            : await students.GetByMatriculaAsync(command.Matricula!.Trim(), cancellationToken);

        if (student is null)
            throw new BusinessException("No se encontró el alumno.", 404);

        if (student.Status == StudentStatus.Baja)
            throw new BusinessException("El alumno está dado de baja; no se pueden registrar movimientos.");

        var utc = clock.ToUtc(command.OccurredAt ?? clock.LocalNow);

        if (utc > clock.UtcNow.AddMinutes(1))
            throw new BusinessException("No se pueden registrar movimientos con fecha futura.");

        if (utc < clock.UtcNow.AddDays(-MaxDaysBack))
            throw new BusinessException("Solo se permiten registros manuales de los últimos 30 días.");

        var type = string.IsNullOrWhiteSpace(command.Type)
            ? await NextTypeAsync(student.StudentId, utc, cancellationToken)
            : MovementTypes.Parse(command.Type)!.Value;

        var record = new Attendance(student.StudentId, type, utc, AttendanceSource.Manual,
            command.Reason.Trim(), command.RegisteredBy);

        await attendance.AddAsync(record, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return record.ToDto(student, clock);
    }

    // El contrario al último movimiento de ese día.
    private async Task<AttendanceType> NextTypeAsync(Guid studentId, DateTime utc, CancellationToken ct)
    {
        var (fromUtc, toUtc) = clock.DayRangeUtc(DateOnly.FromDateTime(clock.ToLocal(utc)));
        var sameDay = await attendance.GetByStudentAsync(studentId, fromUtc, toUtc, ct);

        return MovementTypes.NextAfter(sameDay.OrderBy(a => a.ScanDateTime).LastOrDefault());
    }
}
