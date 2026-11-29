using IPIC.Application.DTOs;

namespace IPIC.Application.Reports.Shared;

public interface IAttendanceReportBuilder
{
    /// <summary>Calcula el reporte de asistencia. Los filtros deben venir ya validados.</summary>
    Task<AttendanceReportDto> BuildAsync(ReportQuery query, CancellationToken ct);
}
