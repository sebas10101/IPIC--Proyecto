namespace IPIC.Application.Abstractions;

public interface IPasswordHasher
{
    string Hash(string password);

    /// <summary>false (sin lanzar) si la contraseña o el hash están vacíos o mal formados.</summary>
    bool Verify(string password, string storedHash);
}
