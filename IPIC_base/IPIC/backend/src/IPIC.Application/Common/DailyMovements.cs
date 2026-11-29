using IPIC.Application.Abstractions;
using IPIC.Domain.Entities;

namespace IPIC.Application.Common;

internal static class DailyMovements
{
    /// <summary>Día local → alumno → sus movimientos en orden cronológico.</summary>
    public static Dictionary<DateOnly, Dictionary<Guid, List<Attendance>>> Group(
        IEnumerable<Attendance> records, ISchoolClock clock) =>
        records
            .GroupBy(r => DateOnly.FromDateTime(clock.ToLocal(r.ScanDateTime)))
            .ToDictionary(
                day => day.Key,
                day => day.GroupBy(r => r.StudentId)
                          .ToDictionary(s => s.Key, s => s.OrderBy(r => r.ScanDateTime).ToList()));

    /// <summary>true si la primera entrada del día fue un retardo.</summary>
    public static bool IsLateDay(IEnumerable<Attendance> dayRecords, ISchoolClock clock)
    {
        var firstEntry = dayRecords.FirstOrDefault(r => r.Type == AttendanceType.Entry);
        return firstEntry is not null && clock.IsLate(firstEntry.ScanDateTime);
    }
}
