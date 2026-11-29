using MediatR;

namespace IPIC.Application.Dashboard.GetDashboard;

/// <summary>El panel depende del rol; por eso el tipo de respuesta es object.</summary>
public sealed record GetDashboardQuery(string? Role, Guid StudentId) : IRequest<object>;
