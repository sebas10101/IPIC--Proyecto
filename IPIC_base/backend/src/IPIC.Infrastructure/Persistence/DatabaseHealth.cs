using IPIC.Application.Abstractions;
using IPIC.Domain.Exceptions;

namespace IPIC.Infrastructure.Persistence;

/// <summary>Estado de la conexión. Los repositorios lo consultan antes de operar.</summary>
public sealed class DatabaseHealth : IDatabaseStatus, IDatabaseOutageSimulator
{
    private volatile bool _available = true;

    public bool IsAvailable => _available;

    public void SetAvailable(bool available) => _available = available;

    public void EnsureAvailable()
    {
        if (!_available)
            throw new DataSourceUnavailableException();
    }
}
