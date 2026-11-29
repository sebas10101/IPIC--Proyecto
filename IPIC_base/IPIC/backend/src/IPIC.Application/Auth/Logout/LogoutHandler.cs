using IPIC.Application.Abstractions;
using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Auth.Logout;

/// <summary>Historia 10: el token deja de servir aunque no haya expirado.</summary>
public sealed class LogoutHandler(ITokenRevocationStore revocations) : IRequestHandler<LogoutCommand, MessageDto>
{
    public Task<MessageDto> Handle(LogoutCommand command, CancellationToken cancellationToken)
    {
        var expires = long.TryParse(command.ExpiresClaim, out var seconds)
            ? DateTimeOffset.FromUnixTimeSeconds(seconds).UtcDateTime
            : DateTime.UtcNow.AddHours(2);

        if (!string.IsNullOrEmpty(command.TokenId))
            revocations.Revoke(command.TokenId, expires);

        return Task.FromResult(new MessageDto { Message = "Sesión cerrada correctamente." });
    }
}
