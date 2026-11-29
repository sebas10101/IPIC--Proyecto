using IPIC.Domain.Entities;
using IPIC.Domain.Repositories;
using IPIC.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IPIC.Infrastructure.Repositories;

public sealed class EfIncidentResolutionRepository(IpicDbContext db, DatabaseHealth health) : IIncidentResolutionRepository
{
    public async Task<IReadOnlyList<IncidentResolution>> GetAllAsync(CancellationToken ct)
    {
        health.EnsureAvailable();
        return await db.IncidentResolutions.AsNoTracking().ToListAsync(ct);
    }

    public async Task AddAsync(IncidentResolution resolution, CancellationToken ct)
    {
        health.EnsureAvailable();

        if (!await db.IncidentResolutions.AnyAsync(r => r.Key == resolution.Key, ct))
            await db.IncidentResolutions.AddAsync(resolution, ct);
    }
}
