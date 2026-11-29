using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Dashboard.GetStaffDashboard;

public sealed record GetStaffDashboardQuery(string Role) : IRequest<DashboardDto>;
