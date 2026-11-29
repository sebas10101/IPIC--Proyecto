using System.Collections.Concurrent;
using IPIC.Application.Abstractions;

namespace IPIC.Infrastructure.Security;

public sealed class InMemoryTokenRevocationStore : ITokenRevocationStore
{
    private readonly ConcurrentDictionary<string, DateTime> _revoked = new();

    public void Revoke(string tokenId, DateTime expiresUtc)
    {
        if (string.IsNullOrWhiteSpace(tokenId)) return;

        _revoked[tokenId] = expiresUtc;

        // Limpieza: los tokens ya vencidos no necesitan seguir en la lista.
        var now = DateTime.UtcNow;
        foreach (var item in _revoked.Where(x => x.Value < now).ToList())
            _revoked.TryRemove(item.Key, out _);
    }

    public bool IsRevoked(string tokenId) =>
        !string.IsNullOrWhiteSpace(tokenId) && _revoked.ContainsKey(tokenId);
}
