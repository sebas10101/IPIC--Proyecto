using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using IPIC.Application.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace IPIC.Infrastructure.Security;

public sealed class QrTokenService : IQrTokenGenerator, IQrTokenValidator
{
    private const string StudentClaim = "student_id";
    private const string PurposeClaim = "purpose";
    private const string QrPurpose = "qr";

    private readonly SymmetricSecurityKey _key;

    public QrTokenService(IConfiguration configuration)
    {
        _key = new SymmetricSecurityKey(JwtKeyProvider.GetKeyBytes(configuration));
    }

    // QR estático: el token NO expira (sin "exp") y es siempre el mismo para un alumno.
    public string Generate(Guid studentId)
    {
        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(StudentClaim, studentId.ToString()),
                new Claim(PurposeClaim, QrPurpose)
            }),
            SigningCredentials = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256)
        };

        var handler = new JwtSecurityTokenHandler();
        return handler.WriteToken(handler.CreateToken(descriptor));
    }

    public Guid Validate(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return Guid.Empty;

        try
        {
            var handler = new JwtSecurityTokenHandler();
            var principal = handler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = _key,
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = false,          // el QR no caduca
                RequireExpirationTime = false
            }, out _);

            // Evita que un token de login se use como si fuera un QR
            if (principal.FindFirst(PurposeClaim)?.Value != QrPurpose)
                return Guid.Empty;

            return Guid.TryParse(principal.FindFirst(StudentClaim)?.Value, out var id)
                ? id
                : Guid.Empty;
        }
        catch (Exception)
        {
            return Guid.Empty;
        }
    }
}
