using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Incidents.ResolveIncident;

public sealed record ResolveIncidentCommand(string Id, string ResolvedBy, string? Note) : IRequest<IncidentDto>;
