namespace IPIC.Domain.Entities;

/// <summary>Marca que una incidencia (identificada por su clave) ya fue atendida.</summary>
public class IncidentResolution
{
    public string Key { get; set; } = string.Empty;
    public string ResolvedBy { get; set; } = string.Empty;
    public DateTime ResolvedAtUtc { get; set; } = DateTime.UtcNow;
    public string? Note { get; set; }
}
