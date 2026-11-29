using IPIC.Application.Abstractions;
using IPIC.Application.Common;
using IPIC.Application.Incidents.Detection;
using IPIC.Application.DTOs;
using IPIC.Domain.Entities;
using IPIC.Domain.Repositories;
using IPIC.Domain.Rules;
using MediatR;

namespace IPIC.Application.Incidents.ResolveIncident;

public sealed class ResolveIncidentHandler(
    IIncidentDetector detector,
    IIncidentResolutionRepository resolutions,
    IUnidadDeTrabajo unitOfWork,
    ISchoolClock clock) : IRequestHandler<ResolveIncidentCommand, IncidentDto>
{
    public async Task<IncidentDto> Handle(ResolveIncidentCommand command, CancellationToken cancellationToken)
    {
        var incident = await detector.FindAsync(command.Id, clock.LocalToday, cancellationToken)
            ?? throw new BusinessException("No se encontró la incidencia.", 404);

        if (incident.Status == IncidentStatuses.Attended)
            throw new BusinessException("La incidencia ya fue atendida.", 409);

        var resolution = new IncidentResolution
        {
            Key = incident.Id,
            ResolvedBy = command.ResolvedBy,
            ResolvedAtUtc = clock.UtcNow,
            Note = string.IsNullOrWhiteSpace(command.Note) ? null : command.Note.Trim()
        };

        await resolutions.AddAsync(resolution, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        incident.Status = IncidentStatuses.Attended;
        incident.ResolvedBy = resolution.ResolvedBy;
        incident.ResolvedAtUtc = resolution.ResolvedAtUtc;
        incident.Note = resolution.Note;

        return incident;
    }
}
