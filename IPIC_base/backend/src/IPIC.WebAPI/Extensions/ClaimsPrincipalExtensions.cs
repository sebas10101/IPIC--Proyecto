using System.Security.Claims;

namespace IPIC.WebAPI.Extensions;

/// <summary>Lectura de los datos de sesión que viajan en el token.</summary>
public static class ClaimsPrincipalExtensions
{
    public static string Username(this ClaimsPrincipal user) => user.Identity?.Name ?? "desconocido";

    public static string? Role(this ClaimsPrincipal user) =>
        user.FindFirst(ClaimTypes.Role)?.Value ?? user.FindFirst("role")?.Value;

    public static Guid StudentId(this ClaimsPrincipal user) =>
        Guid.TryParse(user.FindFirst("student_id")?.Value, out var id) ? id : Guid.Empty;

    public static string? TokenId(this ClaimsPrincipal user) => user.FindFirst("jti")?.Value;

    public static string? TokenExpiry(this ClaimsPrincipal user) => user.FindFirst("exp")?.Value;
}
