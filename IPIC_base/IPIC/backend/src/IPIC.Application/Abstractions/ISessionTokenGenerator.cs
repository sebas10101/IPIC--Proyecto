using IPIC.Domain.Entities;

namespace IPIC.Application.Abstractions;

public interface ISessionTokenGenerator
{
    /// <summary>Token de sesión (JWT) del usuario autenticado.</summary>
    string Generate(User user);
}
