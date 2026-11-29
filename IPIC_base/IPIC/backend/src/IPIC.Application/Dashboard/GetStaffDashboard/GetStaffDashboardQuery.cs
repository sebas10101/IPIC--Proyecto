using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Dashboard.GetStaffDashboard;

public sealed record GetStaffDashboardQuery(string Role, int TrendDays) : IRequest<DashboardDto>;
