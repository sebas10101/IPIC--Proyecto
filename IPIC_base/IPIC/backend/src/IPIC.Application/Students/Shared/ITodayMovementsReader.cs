using IPIC.Domain.Entities;

namespace IPIC.Application.Students.Shared;

public interface ITodayMovementsReader
{
    /// <summary>Último movimiento de hoy de cada alumno que tenga alguno.</summary>
    Task<IReadOnlyDictionary<Guid, Attendance>> GetLastByStudentAsync(CancellationToken ct);
}
