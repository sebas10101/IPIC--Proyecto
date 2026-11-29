namespace IPIC.Domain.Rules;

/// <summary>Nombres de roles y combinaciones usadas en [Authorize(Roles = ...)].</summary>
public static class RoleNames
{
    public const string Alumno = "Alumno";
    public const string Administrativo = "Administrativo";
    public const string Directivo = "Directivo";
    public const string ScannerDevice = "ScannerDevice";

    // Personal que consulta el panel de indicadores.
    public const string Staff = "Administrativo,Directivo";
}
