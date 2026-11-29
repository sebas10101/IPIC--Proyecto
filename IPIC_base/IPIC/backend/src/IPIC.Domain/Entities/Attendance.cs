namespace IPIC.Domain.Entities;

public enum AttendanceSource
{
    Qr = 1,
    Manual = 2
}

public class Attendance
{
    public Guid Id { get; private set; }
    public Guid StudentId { get; private set; }
    public AttendanceType Type { get; private set; }
    public DateTime ScanDateTime { get; private set; }
    public AttendanceSource Source { get; private set; } = AttendanceSource.Qr;
    public string? Note { get; private set; }
    public string? RegisteredBy { get; private set; }

    // Constructor sin parámetros: lo usa Entity Framework al leer registros de la base.
    private Attendance() { }

    public Attendance(Guid studentId, AttendanceType type)
    {
        Id = Guid.NewGuid();
        StudentId = studentId;
        Type = type;
        ScanDateTime = DateTime.UtcNow;
    }

    // Para registro manual y datos de ejemplo (fecha/hora explícita en UTC).
    public Attendance(Guid studentId, AttendanceType type, DateTime scanUtc,
        AttendanceSource source, string? note = null, string? registeredBy = null)
    {
        Id = Guid.NewGuid();
        StudentId = studentId;
        Type = type;
        ScanDateTime = DateTime.SpecifyKind(scanUtc, DateTimeKind.Utc);
        Source = source;
        Note = note;
        RegisteredBy = registeredBy;
    }
}
