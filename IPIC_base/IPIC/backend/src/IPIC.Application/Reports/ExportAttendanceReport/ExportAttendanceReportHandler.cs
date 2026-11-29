using IPIC.Application.Abstractions;
using IPIC.Application.Common;
using IPIC.Application.Reports.Shared;
using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Reports.ExportAttendanceReport;

public sealed class ExportAttendanceReportHandler(
    IAttendanceReportBuilder builder, IEnumerable<IAttendanceReportExporter> exporters)
    : IRequestHandler<ExportAttendanceReportQuery, ReportFileDto>
{
    public async Task<ReportFileDto> Handle(ExportAttendanceReportQuery query, CancellationToken cancellationToken)
    {
        var report = await builder.BuildAsync(query.Filters, cancellationToken);

        if (report.Students.Count == 0 || report.Summary.SchoolDays == 0)
            throw new BusinessException("No hay datos para exportar con los filtros y el periodo indicados.", 404);

        return exporters.Find(query.Format)!.Export(report);
    }
}
