using IPIC.Application.DTOs;

namespace IPIC.Application.Abstractions;

/// <summary>Exporta el reporte de asistencia. Para agregar un formato se registra otra implementación.</summary>
public interface IAttendanceReportExporter
{
    /// <summary>Valores del parámetro "format" que atiende (el primero es el principal).</summary>
    IReadOnlyCollection<string> Formats { get; }

    ReportFileDto Export(AttendanceReportDto report);
}
