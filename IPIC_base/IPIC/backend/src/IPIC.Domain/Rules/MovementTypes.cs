using IPIC.Domain.Entities;

namespace IPIC.Domain.Rules;

public static class MovementTypes
{
    public const string InvalidTypeMessage = "El tipo debe ser Entry/Entrada o Exit/Salida.";

    public static AttendanceType? Parse(string text) => text.Trim().ToLowerInvariant() switch
    {
        "entry" or "entrada" => AttendanceType.Entry,
        "exit" or "salida" => AttendanceType.Exit,
        _ => null
    };

    /// <summary>Sin movimiento previo (o el último fue salida) toca entrada; si no, salida.</summary>
    public static AttendanceType NextAfter(Attendance? last) =>
        last is null || last.Type == AttendanceType.Exit ? AttendanceType.Entry : AttendanceType.Exit;

    public static string Label(AttendanceType type) => type == AttendanceType.Entry ? "Entrada" : "Salida";
}
