namespace IPIC.Application.Common;

/// <summary>Reglas de negocio configurables (sección "School" de appsettings.json).</summary>
public class SchoolSettings
{
    // Querétaro / Centro de México: UTC-6
    public int UtcOffsetHours { get; set; } = -6;

    // Hora de entrada y tolerancia: después de EntryTime + tolerancia se considera retardo.
    public string EntryTime { get; set; } = "07:00";
    public int LateToleranceMinutes { get; set; } = 10;

    // Historia 08: criterios de alertas
    public int FrequentLateThreshold { get; set; } = 3;      // retardos para considerarlos frecuentes
    public int FrequentLateWindowDays { get; set; } = 30;    // ventana en días
    public int MaxScansPerDay { get; set; } = 6;             // más movimientos que esto en un día = inusual
    public string UnusualBeforeTime { get; set; } = "06:00"; // movimientos antes de esta hora = inusual
    public string UnusualAfterTime { get; set; } = "20:00";  // movimientos desde esta hora = inusual
    public string AbsenceCutoffTime { get; set; } = "09:00"; // desde esta hora el día de hoy cuenta ausencias

    // Historia 01: bloqueo por intentos fallidos
    public int MaxFailedLogins { get; set; } = 3;
    public int LockoutMinutes { get; set; } = 5;

    // Historia 02: el lector se considera desconectado si no da señal en este tiempo
    public int ReaderTimeoutSeconds { get; set; } = 60;
}
