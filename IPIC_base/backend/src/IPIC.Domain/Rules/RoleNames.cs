namespace IPIC.Domain.Rules;

/// <summary>Nombres de roles y combinaciones usadas en [Authorize(Roles = ...)].</summary>
public static class RoleNames
{
    public const string Alumno = "Alumno";
    public const string Administrativo = "Administrativo";
    public const string Directivo = "Directivo";
    public const string Prefecto = "Prefecto";
    public const string ScannerDevice = "ScannerDevice";

    // Personal que consulta y gestiona alumnos, historial e incidencias.
    public const string Staff = "Administrativo,Prefecto,Directivo";

    // Personal que gestiona (registro manual, resolver incidencias).
    public const string Operators = "Administrativo,Prefecto";

    // Reportes y exportaciones.
    public const string Management = "Administrativo,Directivo";

    // Quién puede validar un QR.
    public const string QrValidators = "ScannerDevice,Administrativo,Directivo";
}
