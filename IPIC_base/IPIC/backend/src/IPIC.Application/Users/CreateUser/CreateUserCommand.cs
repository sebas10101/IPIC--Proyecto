using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Users.CreateUser;

public sealed record CreateUserCommand : IRequest<UserDto>
{
    public string FullName { get; init; } = string.Empty;
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string Role { get; init; } = string.Empty;

    // Obligatoria cuando Role = "Alumno": enlaza la cuenta con un alumno registrado.
    public string? Matricula { get; init; }
}
