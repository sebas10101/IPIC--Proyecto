using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Dashboard.GetStudentDashboard;

public sealed record GetStudentDashboardQuery(Guid StudentId) : IRequest<StudentDashboardDto>;
