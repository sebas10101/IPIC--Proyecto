using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Executive.GetExecutiveOverview;

public sealed record GetExecutiveOverviewQuery : IRequest<ExecutiveOverviewDto>;
