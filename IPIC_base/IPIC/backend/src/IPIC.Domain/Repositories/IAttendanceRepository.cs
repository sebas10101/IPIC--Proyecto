using IPIC.Domain.Entities;

namespace IPIC.Domain.Repositories;

public interface IAttendanceRepository
{
    /// <summary>Último movimiento del alumno en el día UTC indicado, o null si no hay.</summary>
    Task<Attendance?> GetLastOfDayAsync(Guid studentId, DateTime date, CancellationToken ct);

    /// <summary>Movimientos del alumno entre fromUtc (incluido) y toUtc (excluido), en orden cronológico.</summary>
    Task<IReadOnlyList<Attendance>> GetByStudentAsync(Guid studentId, DateTime fromUtc, DateTime toUtc, CancellationToken ct);

    /// <summary>Movimientos de todos los alumnos entre fromUtc (incluido) y toUtc (excluido), en orden cronológico.</summary>
    Task<IReadOnlyList<Attendance>> GetRangeAsync(DateTime fromUtc, DateTime toUtc, CancellationToken ct);

    /// <summary>Agrega el movimiento. Se persiste con IUnidadDeTrabajo.</summary>
    Task AddAsync(Attendance attendance, CancellationToken ct);
}
