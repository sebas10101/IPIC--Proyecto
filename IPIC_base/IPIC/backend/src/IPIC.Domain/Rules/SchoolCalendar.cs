namespace IPIC.Domain.Rules;

public static class SchoolCalendar
{
    public static bool IsWeekend(DateOnly day) => day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
}
