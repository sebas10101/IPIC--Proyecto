namespace IPIC.Domain.Rules;

public static class IncidentTypes
{
    public const string FrequentLate = "RetardosFrecuentes";
    public const string Absence = "Ausencia";
    public const string Unusual = "RegistroInusual";

    public static IReadOnlyList<string> All { get; } = [FrequentLate, Absence, Unusual];
}

public static class IncidentStatuses
{
    public const string Pending = "Pendiente";
    public const string Attended = "Atendida";

    public static IReadOnlyList<string> All { get; } = [Pending, Attended];
}

public static class IncidentSeverities
{
    public const string High = "Alta";
    public const string Medium = "Media";
    public const string Low = "Baja";

    /// <summary>Orden de prioridad: menor número, más urgente.</summary>
    public static int Order(string severity) => severity switch
    {
        High => 0,
        Medium => 1,
        _ => 2
    };
}
