using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Auth.Login;

public sealed record LoginCommand : IRequest<LoginResponseDto>
{
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;

    // Opcional: "Alumno", "Administrativo", "Directivo", "Prefecto" o "ScannerDevice".
    public string? Profile { get; init; }
}
