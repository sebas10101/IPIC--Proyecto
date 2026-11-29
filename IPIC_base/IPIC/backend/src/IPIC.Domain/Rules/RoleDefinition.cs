namespace IPIC.Domain.Rules;

public enum DashboardKind
{
    None = 0,
    Staff = 1,
    Student = 2
}

public sealed record MenuOption(string Key, string Label, string Route);

public sealed record RoleDefinition(
    string Name,
    string Description,
    IReadOnlyList<MenuOption> Menu,
    DashboardKind Dashboard = DashboardKind.None,
    int TrendDays = 0);
