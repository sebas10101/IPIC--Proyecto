using System.Text;
using Microsoft.Extensions.Configuration;

namespace IPIC.Infrastructure.Security;

public static class JwtKeyProvider
{
    /// <summary>Lee la llave JWT de la configuración (Jwt:Key).</summary>
    public static byte[] GetKeyBytes(IConfiguration configuration)
    {
        var secret = configuration["Jwt:Key"];

        if (string.IsNullOrWhiteSpace(secret) || secret.Length < 32)
        {
            throw new InvalidOperationException(
                "Falta Jwt:Key en la configuración (appsettings, variable de entorno Jwt__Key o user-secrets) " +
                "o tiene menos de 32 caracteres.");
        }

        return Encoding.UTF8.GetBytes(secret);
    }
}
