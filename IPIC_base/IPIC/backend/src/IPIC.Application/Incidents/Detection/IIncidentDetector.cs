using IPIC.Application.DTOs;

namespace IPIC.Application.Incidents.Detection;

public interface IIncidentDetector
{
    /// <summary>Incidencias calculadas del periodo (días locales, incluidos), con su estado de atención.</summary>
    Task<IReadOnlyList<IncidentDto>> DetectAsync(DateOnly from, DateOnly to, CancellationToken ct);
}
