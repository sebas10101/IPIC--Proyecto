using IPIC.Application.Abstractions;
using IPIC.Domain.Entities;
using IPIC.Domain.Repositories;

namespace IPIC.Application.Students.Shared;

public sealed class TodayMovementsReader(IAttendanceRepository attendance, ISchoolClock clock) : ITodayMovementsReader
{
    public async Task<IReadOnlyDictionary<Guid, Attendance>> GetLastByStudentAsync(CancellationToken ct)
    {
        var (fromUtc, toUtc) = clock.DayRangeUtc(clock.LocalToday);
        var records = await attendance.GetRangeAsync(fromUtc, toUtc, ct);

        return records
            .GroupBy(a => a.StudentId)
            .ToDictionary(g => g.Key, g => g.OrderBy(a => a.ScanDateTime).Last());
    }
}
