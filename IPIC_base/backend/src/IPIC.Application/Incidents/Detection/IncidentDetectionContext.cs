using IPIC.Domain.Entities;

namespace IPIC.Application.Incidents.Detection;

/// <summary>Datos ya cargados que comparten las reglas de detección.</summary>
public sealed record IncidentDetectionContext(
    DateOnly From,
    DateOnly To,
    DateOnly Today,
    DateOnly LateWindowStart,
    IReadOnlyList<Student> Students,
    Dictionary<DateOnly, Dictionary<Guid, List<Attendance>>> ByDay);
