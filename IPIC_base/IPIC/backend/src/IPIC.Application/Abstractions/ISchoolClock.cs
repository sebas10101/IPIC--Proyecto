namespace IPIC.Application.Abstractions;

/// <summary>Convierte entre UTC y la hora local de la escuela y aplica reglas de horario.</summary>
public interface ISchoolClock
{
    DateTime UtcNow { get; }
    DateTime LocalNow { get; }
    DateOnly LocalToday { get; }

    DateTime ToLocal(DateTime utc);
    DateTime ToUtc(DateTime local);

    /// <summary>Inicio (incluido) y fin (excluido) del día local indicado, expresados en UTC.</summary>
    (DateTime FromUtc, DateTime ToUtc) DayRangeUtc(DateOnly localDay);

    /// <summary>true si la entrada (UTC) llegó después de la hora de entrada + tolerancia.</summary>
    bool IsLate(DateTime entryUtc);

    /// <summary>true si el movimiento (UTC) ocurrió fuera del horario razonable.</summary>
    bool IsOutsideHours(DateTime scanUtc);

    /// <summary>true si ya pasó la hora a partir de la cual el día de hoy cuenta ausencias.</summary>
    bool IsPastAbsenceCutoff();
}
