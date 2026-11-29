using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Incidents.GetIncident;

public sealed record GetIncidentQuery(string Id) : IRequest<IncidentDto>;
