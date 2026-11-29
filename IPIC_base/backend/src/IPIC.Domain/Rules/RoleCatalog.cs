namespace IPIC.Domain.Rules;

/// <summary>
/// Catálogo de perfiles y tipo de panel de cada uno (historia 03).
/// Un rol que no aparece aquí no tiene panel y no recibe permisos adicionales.
/// </summary>
public static class RoleCatalog
{
    public static IReadOnlyList<RoleDefinition> All { get; } =
    [
        new(RoleNames.Administrativo,
            "Consulta indicadores y usa las herramientas de gestión autorizadas.",
            DashboardKind.Staff),
        new(RoleNames.Directivo,
            "Consulta los indicadores generales.",
            DashboardKind.Staff),
        new(RoleNames.Alumno,
            "Consulta su estado y su historial.",
            DashboardKind.Student),
        new(RoleNames.ScannerDevice,
            "Dispositivo lector de la puerta (envía su señal de vida).")
    ];

    public static RoleDefinition? Find(string? role) =>
        All.FirstOrDefault(r => string.Equals(r.Name, role, StringComparison.OrdinalIgnoreCase));
}
