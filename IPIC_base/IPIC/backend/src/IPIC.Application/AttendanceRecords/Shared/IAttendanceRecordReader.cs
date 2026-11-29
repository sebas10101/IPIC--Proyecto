using IPIC.Application.DTOs;
using IPIC.Domain.Entities;

namespace IPIC.Application.AttendanceRecords.Shared;

public interface IAttendanceRecordReader
{
    /// <summary>Convierte movimientos a DTO resolviendo los datos de cada alumno.</summary>
    Task<IReadOnlyList<AttendanceRecordDto>> ToDtosAsync(IReadOnlyList<Attendance> records, CancellationToken ct);
}
