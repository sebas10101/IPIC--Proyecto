using IPIC.Application.DTOs;

namespace IPIC.Application.Incidents.Detection;

/// <summary>Un criterio de detección. Para agregar otro: nueva implementación y su registro.</summary>
public interface IIncidentRule
{
    IEnumerable<IncidentDto> Evaluate(IncidentDetectionContext context);
}
