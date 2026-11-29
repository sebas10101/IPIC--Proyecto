using IPIC.Application.Abstractions;
using IPIC.Application.Common;
using IPIC.Application.DTOs;
using IPIC.Domain.Entities;
using IPIC.Domain.Rules;

namespace IPIC.Application.Dashboard.GetStaffDashboard;

/// <summary>Tendencia diaria del panel (solo días hábiles).</summary>
internal static class DashboardTrend
{
    public static List<DailyStatDto> Build(
        DateOnly from, DateOnly today, IReadOnlyList<Student> activeStudents,
        Dictionary<DateOnly, Dictionary<Guid, List<Attendance>>> byDay, ISchoolClock clock)
    {
        var trend = new List<DailyStatDto>();

        for (var day = from; day <= today; day = day.AddDays(1))
        {
            if (SchoolCalendar.IsWeekend(day)) continue;

            var stat = new DailyStatDto { Date = day.ToString("yyyy-MM-dd") };

            if (byDay.TryGetValue(day, out var dayMap))
            {
                var all = dayMap.Values.SelectMany(x => x).ToList();
                stat.Entries = all.Count(r => r.Type == AttendanceType.Entry);
                stat.Exits = all.Count(r => r.Type == AttendanceType.Exit);
                stat.Lates = dayMap.Values.Count(records => DailyMovements.IsLateDay(records, clock));

                if (day < today || clock.IsPastAbsenceCutoff())
                    stat.Absences = activeStudents.Count(s => !dayMap.ContainsKey(s.StudentId));
            }

            trend.Add(stat);
        }

        return trend;
    }
}
