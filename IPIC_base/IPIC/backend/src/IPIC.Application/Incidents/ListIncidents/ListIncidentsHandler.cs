using IPIC.Application.Abstractions;
using IPIC.Application.Incidents.Detection;
using IPIC.Application.Incidents.Shared;
using IPIC.Application.DTOs;
using IPIC.Domain.Rules;
using MediatR;

namespace IPIC.Application.Incidents.ListIncidents;

public sealed class ListIncidentsHandler(IIncidentDetector detector, ISchoolClock clock)
    : IRequestHandler<ListIncidentsQuery, IncidentListDto>
{
    public async Task<IncidentListDto> Handle(ListIncidentsQuery query, CancellationToken cancellationToken)
    {
        var (from, to) = IncidentPeriod.Resolve(query.From, query.To, clock.LocalToday);
        IEnumerable<IncidentDto> items = await detector.DetectAsync(from, to, cancellationToken);

        if (!string.IsNullOrWhiteSpace(query.Type))
            items = items.Where(i => string.Equals(i.Type, query.Type.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(query.Status))
            items = items.Where(i => string.Equals(i.Status, query.Status.Trim(), StringComparison.OrdinalIgnoreCase));
        if (query.StudentId.HasValue)
            items = items.Where(i => i.StudentId == query.StudentId.Value);
        if (!string.IsNullOrWhiteSpace(query.Specialty))
        {
            var specialty = TextNormalizer.Normalize(query.Specialty);
            items = items.Where(i => TextNormalizer.Normalize(i.Specialty) == specialty);
        }

        var list = items.ToList();

        return new IncidentListDto
        {
            Total = list.Count,
            Pending = list.Count(i => i.Status == IncidentStatuses.Pending),
            From = from.ToString("yyyy-MM-dd"),
            To = to.ToString("yyyy-MM-dd"),
            Message = list.Count == 0 ? "No hay incidencias en el periodo consultado." : null,
            Items = list
        };
    }
}
