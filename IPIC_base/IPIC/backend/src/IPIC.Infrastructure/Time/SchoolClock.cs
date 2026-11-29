using IPIC.Application.Abstractions;
using IPIC.Application.Common;

namespace IPIC.Infrastructure.Time;

public sealed class SchoolClock : ISchoolClock
{
    private readonly SchoolSettings _settings;
    private readonly TimeOnly _entry;
    private readonly TimeOnly _before;
    private readonly TimeOnly _after;
    private readonly TimeOnly _cutoff;

    public SchoolClock(SchoolSettings settings)
    {
        _settings = settings;
        _entry = TimeOnly.Parse(settings.EntryTime);
        _before = TimeOnly.Parse(settings.UnusualBeforeTime);
        _after = TimeOnly.Parse(settings.UnusualAfterTime);
        _cutoff = TimeOnly.Parse(settings.AbsenceCutoffTime);
    }

    public DateTime UtcNow => DateTime.UtcNow;
    public DateTime LocalNow => ToLocal(DateTime.UtcNow);
    public DateOnly LocalToday => DateOnly.FromDateTime(LocalNow);

    public DateTime ToLocal(DateTime utc) =>
        DateTime.SpecifyKind(utc, DateTimeKind.Unspecified).AddHours(_settings.UtcOffsetHours);

    public DateTime ToUtc(DateTime local) =>
        DateTime.SpecifyKind(local.AddHours(-_settings.UtcOffsetHours), DateTimeKind.Utc);

    public (DateTime FromUtc, DateTime ToUtc) DayRangeUtc(DateOnly localDay)
    {
        var startLocal = localDay.ToDateTime(TimeOnly.MinValue);
        var from = ToUtc(startLocal);
        return (from, from.AddDays(1));
    }

    public bool IsLate(DateTime entryUtc)
    {
        var t = TimeOnly.FromDateTime(ToLocal(entryUtc));
        return t > _entry.AddMinutes(_settings.LateToleranceMinutes);
    }

    public bool IsOutsideHours(DateTime scanUtc)
    {
        var t = TimeOnly.FromDateTime(ToLocal(scanUtc));
        return t < _before || t >= _after;
    }

    public bool IsPastAbsenceCutoff() => TimeOnly.FromDateTime(LocalNow) >= _cutoff;
}
