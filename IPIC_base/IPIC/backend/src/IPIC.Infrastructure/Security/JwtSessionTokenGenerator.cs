using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using IPIC.Application.Abstractions;
using IPIC.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace IPIC.Infrastructure.Security;

public sealed class JwtSessionTokenGenerator(IConfiguration configuration) : ISessionTokenGenerator
{
    public string Generate(User user)
    {
        var claims = new[]
        {
            new Claim("student_id", user.StudentId.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role),
            // jti: identifica la sesión para poder invalidarla al cerrar sesión (historia 10).
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))
        };

        var key = new SymmetricSecurityKey(JwtKeyProvider.GetKeyBytes(configuration));
        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddHours(2),
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature)
        };

        var handler = new JwtSecurityTokenHandler();
        return handler.WriteToken(handler.CreateToken(descriptor));
    }
}
