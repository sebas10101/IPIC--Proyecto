using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Reports.GetAttendanceReport;

public sealed record GetAttendanceReportQuery(ReportQuery Filters) : IRequest<AttendanceReportDto>;
