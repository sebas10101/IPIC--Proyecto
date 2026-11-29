using IPIC.Application.DTOs;

namespace IPIC.Application.Incidents.Detection;

internal static class IncidentDetectorExtensions
{
    private const int LookupDays = 90;

    /// <summary>Busca una incidencia por su clave en los últimos 90 días; null si no existe.</summary>
    public static async Task<IncidentDto?> FindAsync(
        this IIncidentDetector detector, string id, DateOnly today, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(id)) return null;

        var incidents = await detector.DetectAsync(today.AddDays(-LookupDays), today, ct);
        return incidents.FirstOrDefault(i => string.Equals(i.Id, id.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}
