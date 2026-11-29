using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Incidents.ListIncidents;

public sealed record ListIncidentsQuery(
    DateTime? From, DateTime? To, string? Type, string? Status, Guid? StudentId, string? Specialty)
    : IRequest<IncidentListDto>;
