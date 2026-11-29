using IPIC.Application.Reports.Shared;
using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Reports.GetAttendanceReport;

public sealed class GetAttendanceReportHandler(IAttendanceReportBuilder builder)
    : IRequestHandler<GetAttendanceReportQuery, AttendanceReportDto>
{
    public Task<AttendanceReportDto> Handle(GetAttendanceReportQuery query, CancellationToken cancellationToken) =>
        builder.BuildAsync(query.Filters, cancellationToken);
}
