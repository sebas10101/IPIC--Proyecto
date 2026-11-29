using System.Text.Json.Serialization;
using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.AttendanceRecords.RegisterManualAttendance;

public sealed record RegisterManualAttendanceCommand : IRequest<AttendanceRecordDto>
{
    public Guid? StudentId { get; init; }
    public string? Matricula { get; init; }

    // "Entry", "Exit" (o "Entrada"/"Salida"). Si no viene, se alterna según el último movimiento del día.
    public string? Type { get; init; }

    // Fecha y hora local de la escuela. Si no viene, se usa el momento actual.
    public DateTime? OccurredAt { get; init; }

    // Obligatorio: motivo del registro manual (queda en bitácora).
    public string Reason { get; init; } = string.Empty;

    [JsonIgnore] public string RegisteredBy { get; init; } = string.Empty;
}
