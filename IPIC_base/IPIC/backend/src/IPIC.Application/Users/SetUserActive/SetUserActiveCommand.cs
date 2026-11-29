using System.Text.Json.Serialization;
using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Users.SetUserActive;

public sealed record SetUserActiveCommand : IRequest<UserDto>
{
    public bool IsActive { get; init; }

    // Vienen de la ruta y de la sesión, no del cuerpo.
    [JsonIgnore] public int Id { get; init; }
    [JsonIgnore] public string ActingUsername { get; init; } = string.Empty;
}
