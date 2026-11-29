namespace IPIC.Application.Abstractions;

/// <summary>Tokens de sesión invalidados al cerrar sesión (historia 10).</summary>
public interface ITokenRevocationStore
{
    void Revoke(string tokenId, DateTime expiresUtc);
    bool IsRevoked(string tokenId);
}
