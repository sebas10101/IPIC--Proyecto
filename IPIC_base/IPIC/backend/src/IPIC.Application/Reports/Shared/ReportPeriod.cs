using IPIC.Application.DTOs;
using IPIC.Domain.Rules;

namespace IPIC.Application.Reports.Shared;

/// <summary>Periodo y filtros comunes de los reportes: todos validan igual.</summary>
public sealed record ReportPeriod(DateOnly From, DateOnly To)
{
    private const int DefaultDays = 30;
    private const int MaxDays = 120;

    public static ReportPeriod Resolve(ReportQuery query, DateOnly today) =>
        new(query.From.HasValue ? DateOnly.FromDateTime(query.From.Value) : today.AddDays(-(DefaultDays - 1)),
            query.To.HasValue ? DateOnly.FromDateTime(query.To.Value) : today);

    /// <summary>Primer error de los filtros, o null si son válidos.</summary>
    public static string? FindError(ReportQuery query, DateOnly today)
    {
        var (from, to) = Resolve(query, today);

        if (from > to) return "La fecha inicial no puede ser posterior a la fecha final.";
        if (to > today) return "La fecha final no puede ser futura.";
        if (to.DayNumber - from.DayNumber + 1 > MaxDays) return $"El periodo máximo de un reporte es de {MaxDays} días.";
        if (query.Semester is < 1 or > StudentRules.MaxSemester) return $"El semestre debe estar entre 1 y {StudentRules.MaxSemester}.";

        return null;
    }
}
