using System.Text.Json.Serialization;
using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.AttendanceRecords.ValidateAttendance;

public sealed record ValidateAttendanceCommand : IRequest<ValidateAttendanceResultDto>
{
    public string QrToken { get; init; } = string.Empty;

    // Los asigna el servidor a partir de la sesión; no vienen en el cuerpo.
    [JsonIgnore] public string? ActingRole { get; init; }
    [JsonIgnore] public string ActingUsername { get; init; } = string.Empty;
}
