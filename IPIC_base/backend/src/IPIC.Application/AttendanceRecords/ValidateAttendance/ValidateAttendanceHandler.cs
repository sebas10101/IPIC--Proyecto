using IPIC.Application.Abstractions;
using IPIC.Application.Common;
using IPIC.Application.DTOs;
using IPIC.Domain.Entities;
using IPIC.Domain.Repositories;
using IPIC.Domain.Rules;
using MediatR;

namespace IPIC.Application.AttendanceRecords.ValidateAttendance;

public sealed class ValidateAttendanceHandler(
    IAttendanceRepository attendance,
    IStudentRepository students,
    IUnidadDeTrabajo unitOfWork,
    IQrTokenValidator qrTokens,
    IReaderStatusService reader,
    ISchoolClock clock) : IRequestHandler<ValidateAttendanceCommand, ValidateAttendanceResultDto>
{
    // Tiempo mínimo entre dos escaneos del mismo alumno.
    private static readonly TimeSpan MinTimeBetweenScans = TimeSpan.FromSeconds(10);

    public async Task<ValidateAttendanceResultDto> Handle(ValidateAttendanceCommand command, CancellationToken cancellationToken)
    {
        // Cada escaneo del dispositivo lector cuenta como señal de vida.
        if (command.ActingRole == RoleNames.ScannerDevice)
            reader.Touch(command.ActingUsername);

        var studentId = qrTokens.Validate(command.QrToken);
        if (studentId == Guid.Empty)
            throw new BusinessException("Acceso Denegado: Código QR inválido.");

        var student = await students.GetByIdAsync(studentId, cancellationToken);
        if (student is not null && student.Status != StudentStatus.Activo)
            throw new BusinessException($"Acceso Denegado: el alumno {student.FullName} no está activo.");

        var now = clock.UtcNow;
        var last = await attendance.GetLastOfDayAsync(studentId, now.Date, cancellationToken);

        if (last is not null && now - last.ScanDateTime < MinTimeBetweenScans)
            throw new BusinessException("Acceso Denegado: El alumno acaba de escanear. Espera unos minutos.");

        var record = new Attendance(studentId, MovementTypes.NextAfter(last));
        await attendance.AddAsync(record, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var name = student?.FullName ?? "Alumno";

        return new ValidateAttendanceResultDto
        {
            Success = true,
            Message = $"¡Acceso Permitido: {MovementTypes.Label(record.Type)} registrada para {name}!",
            Type = record.Type.ToString(),
            StudentName = name,
            ScanDateTime = record.ScanDateTime
        };
    }
}
