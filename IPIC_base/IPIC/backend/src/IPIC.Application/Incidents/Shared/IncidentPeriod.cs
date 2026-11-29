namespace IPIC.Application.Incidents.Shared;

internal static class IncidentPeriod
{
    private const int DefaultDaysBack = 14;

    public static (DateOnly From, DateOnly To) Resolve(DateTime? from, DateTime? to, DateOnly today) =>
        (from.HasValue ? DateOnly.FromDateTime(from.Value) : today.AddDays(-DefaultDaysBack),
         to.HasValue ? DateOnly.FromDateTime(to.Value) : today);
}
