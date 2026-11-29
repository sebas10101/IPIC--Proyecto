using IPIC.Application.Abstractions;
using IPIC.Application.Common;
using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.SystemStatus.GetHealth;

public sealed class GetHealthHandler(IDatabaseStatus database) : IRequestHandler<GetHealthQuery, HealthDto>
{
    public Task<HealthDto> Handle(GetHealthQuery query, CancellationToken cancellationToken)
    {
        if (!database.IsAvailable)
            throw new BusinessException("La base de datos no está disponible.", 503);

        return Task.FromResult(new HealthDto { Status = "Healthy", Database = "Up", TimeUtc = DateTime.UtcNow });
    }
}
