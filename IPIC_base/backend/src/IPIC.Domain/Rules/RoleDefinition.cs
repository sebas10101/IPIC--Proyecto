namespace IPIC.Domain.Rules;

public enum DashboardKind
{
    None = 0,
    Staff = 1,
    Student = 2
}

public sealed record RoleDefinition(
    string Name,
    string Description,
    DashboardKind Dashboard = DashboardKind.None);
