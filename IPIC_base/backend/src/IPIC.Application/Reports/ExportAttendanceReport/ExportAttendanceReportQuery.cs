using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Reports.ExportAttendanceReport;

public sealed record ExportAttendanceReportQuery(ReportQuery Filters, string? Format) : IRequest<ReportFileDto>;
