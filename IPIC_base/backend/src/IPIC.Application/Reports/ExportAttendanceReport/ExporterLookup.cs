using IPIC.Application.Abstractions;

namespace IPIC.Application.Reports.ExportAttendanceReport;

internal static class ExporterLookup
{
    public static IAttendanceReportExporter? Find(this IEnumerable<IAttendanceReportExporter> exporters, string? format)
    {
        var value = (format ?? string.Empty).Trim().TrimStart('.');
        return exporters.FirstOrDefault(e => e.Formats.Contains(value, StringComparer.OrdinalIgnoreCase));
    }
}
