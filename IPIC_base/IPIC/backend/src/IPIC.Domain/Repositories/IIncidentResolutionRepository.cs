using IPIC.Domain.Entities;

namespace IPIC.Domain.Repositories;

public interface IIncidentResolutionRepository
{
    Task<IReadOnlyList<IncidentResolution>> GetAllAsync(CancellationToken ct);

    /// <summary>Agrega la atención de una incidencia; si la clave ya existe no la duplica.</summary>
    Task AddAsync(IncidentResolution resolution, CancellationToken ct);
}
