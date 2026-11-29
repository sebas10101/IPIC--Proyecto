using IPIC.Domain.Entities;
using IPIC.Domain.Repositories;
using IPIC.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IPIC.Infrastructure.Repositories;

public sealed class EfAttendanceRepository(IpicDbContext db, DatabaseHealth health) : IAttendanceRepository
{
    public async Task<Attendance?> GetLastOfDayAsync(Guid studentId, DateTime date, CancellationToken ct)
    {
        health.EnsureAvailable();
        var from = DateTime.SpecifyKind(date.Date, DateTimeKind.Utc);
        var to = from.AddDays(1);

        return await db.Attendances.AsNoTracking()
            .Where(a => a.StudentId == studentId && a.ScanDateTime >= from && a.ScanDateTime < to)
            .OrderByDescending(a => a.ScanDateTime)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<IReadOnlyList<Attendance>> GetByStudentAsync(
        Guid studentId, DateTime fromUtc, DateTime toUtc, CancellationToken ct)
    {
        health.EnsureAvailable();
        return await db.Attendances.AsNoTracking()
            .Where(a => a.StudentId == studentId && a.ScanDateTime >= fromUtc && a.ScanDateTime < toUtc)
            .OrderBy(a => a.ScanDateTime)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Attendance>> GetRangeAsync(DateTime fromUtc, DateTime toUtc, CancellationToken ct)
    {
        health.EnsureAvailable();
        return await db.Attendances.AsNoTracking()
            .Where(a => a.ScanDateTime >= fromUtc && a.ScanDateTime < toUtc)
            .OrderBy(a => a.ScanDateTime)
            .ToListAsync(ct);
    }

    public async Task AddAsync(Attendance attendance, CancellationToken ct)
    {
        health.EnsureAvailable();
        await db.Attendances.AddAsync(attendance, ct);
    }
}
