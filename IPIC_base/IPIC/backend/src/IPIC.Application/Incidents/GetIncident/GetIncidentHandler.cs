using IPIC.Application.Abstractions;
using IPIC.Application.Common;
using IPIC.Application.Incidents.Detection;
using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Incidents.GetIncident;

public sealed class GetIncidentHandler(IIncidentDetector detector, ISchoolClock clock)
    : IRequestHandler<GetIncidentQuery, IncidentDto>
{
    public async Task<IncidentDto> Handle(GetIncidentQuery query, CancellationToken cancellationToken) =>
        await detector.FindAsync(query.Id, clock.LocalToday, cancellationToken)
        ?? throw new BusinessException("No se encontró la incidencia.", 404);
}
