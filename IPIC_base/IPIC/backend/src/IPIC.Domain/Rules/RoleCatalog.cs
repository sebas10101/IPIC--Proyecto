namespace IPIC.Domain.Rules;

/// <summary>
/// Catálogo de perfiles: menú y tipo de panel (historias 03, 04 y 17).
/// Para agregar un perfil basta con añadir una entrada en All.
/// </summary>
public static class RoleCatalog
{
    public static IReadOnlyList<RoleDefinition> All { get; } =
    [
        new(RoleNames.Administrativo,
            "Administra alumnos, historial, incidencias, reportes y usuarios.",
            [
                new("dashboard", "Dashboard", "/panel/dashboard"),
                new("alumnos", "Alumnos", "/panel/alumnos"),
                new("historial", "Historial", "/panel/historial"),
                new("registro-manual", "Registro manual", "/panel/registro-manual"),
                new("incidencias", "Incidencias", "/panel/incidencias"),
                new("reportes", "Reportes", "/panel/reportes"),
                new("usuarios", "Usuarios", "/panel/usuarios")
            ],
            DashboardKind.Staff, TrendDays: 7),
        new(RoleNames.Prefecto,
            "Consulta alumnos e historial, registra movimientos manuales y atiende incidencias.",
            [
                new("dashboard", "Dashboard", "/panel/dashboard"),
                new("alumnos", "Alumnos", "/panel/alumnos"),
                new("historial", "Historial", "/panel/historial"),
                new("registro-manual", "Registro manual", "/panel/registro-manual"),
                new("incidencias", "Incidencias", "/panel/incidencias")
            ],
            DashboardKind.Staff, TrendDays: 7),
        new(RoleNames.Directivo,
            "Consulta indicadores, incidencias y reportes.",
            [
                new("dashboard", "Dashboard", "/panel/dashboard"),
                new("alumnos", "Alumnos", "/panel/alumnos"),
                new("historial", "Historial", "/panel/historial"),
                new("incidencias", "Incidencias", "/panel/incidencias"),
                new("reportes", "Reportes", "/panel/reportes")
            ],
            DashboardKind.Staff, TrendDays: 30),
        new(RoleNames.Alumno,
            "Consulta su credencial QR, su estado y su historial.",
            [
                new("inicio", "Inicio", "/alumno/inicio"),
                new("credencial", "Credencial", "/alumno/credencial"),
                new("historial", "Historial", "/alumno/historial")
            ],
            DashboardKind.Student),
        new(RoleNames.ScannerDevice,
            "Dispositivo lector de QR en la puerta.",
            [new("lector", "Lector", "/lector")])
    ];

    public static RoleDefinition? Find(string? role) =>
        All.FirstOrDefault(r => string.Equals(r.Name, role, StringComparison.OrdinalIgnoreCase));
}
