using IPIC.Application.Abstractions;

namespace IPIC.Application.AttendanceRecords.Shared;

internal static class AttendanceDateRange
{
    private const int DefaultDays = 30;

    /// <summary>Sin fechas: últimos 30 días. "to" incluye todo ese día (hora de la escuela).</summary>
    public static (DateTime FromUtc, DateTime ToUtc) Resolve(ISchoolClock clock, DateTime? from, DateTime? to)
    {
        var today = clock.LocalToday;
        var fromDay = from.HasValue ? DateOnly.FromDateTime(from.Value) : today.AddDays(-DefaultDays);
        var toDay = to.HasValue ? DateOnly.FromDateTime(to.Value) : today;

        return (clock.DayRangeUtc(fromDay).FromUtc, clock.DayRangeUtc(toDay).ToUtc);
    }
}
