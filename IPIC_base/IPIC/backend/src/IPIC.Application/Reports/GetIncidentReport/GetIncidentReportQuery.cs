using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Reports.GetIncidentReport;

public sealed record GetIncidentReportQuery(ReportQuery Filters) : IRequest<IncidentReportDto>;
