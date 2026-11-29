using IPIC.Application.Abstractions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace IPIC.WebAPI.Setup;

public static class AuthenticationSetup
{
    private const string RevokedFailure = "TOKEN_REVOKED";

    public static IServiceCollection AddApiAuthentication(this IServiceCollection services, byte[] signingKey)
    {
        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(signingKey),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(10)
                };

                options.Events = new JwtBearerEvents
                {
                    // Historia 10: una sesión cerrada ya no sirve aunque el token no haya expirado.
                    OnTokenValidated = context =>
                    {
                        var store = context.HttpContext.RequestServices.GetRequiredService<ITokenRevocationStore>();
                        var tokenId = context.Principal?.FindFirst("jti")?.Value;

                        if (!string.IsNullOrEmpty(tokenId) && store.IsRevoked(tokenId))
                            context.Fail(RevokedFailure);

                        return Task.CompletedTask;
                    },

                    // 401: sin sesión, sesión expirada o sesión cerrada.
                    OnChallenge = context =>
                    {
                        context.HandleResponse();

                        var message = context.AuthenticateFailure switch
                        {
                            SecurityTokenExpiredException => "Tu sesión expiró. Inicia sesión de nuevo.",
                            { Message: RevokedFailure } => "La sesión ya fue cerrada. Inicia sesión de nuevo.",
                            _ => "Debes iniciar sesión para continuar."
                        };

                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        return context.Response.WriteAsJsonAsync(new { message });
                    },

                    // 403: el rol no tiene permiso para el recurso.
                    OnForbidden = context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        return context.Response.WriteAsJsonAsync(
                            new { message = "No tienes permisos para realizar esta operación." });
                    }
                };
            });

        return services.AddAuthorization();
    }
}
