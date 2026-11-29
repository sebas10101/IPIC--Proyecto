namespace IPIC.Application.DTOs;

public class ValidateAttendanceResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? Type { get; set; }          // "Entry" o "Exit"
    public string? StudentName { get; set; }
    public DateTime? ScanDateTime { get; set; }
}

public class AttendanceRecordDto
{
    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;   // "Entry" o "Exit"
    public DateTime ScanDateTime { get; set; }

    // Campos adicionales (el front del alumno puede ignorarlos)
    public string? Matricula { get; set; }
    public string? Source { get; set; }       // "Qr" o "Manual"
    public string? Note { get; set; }
    public string? RegisteredBy { get; set; }
    public string? LocalDate { get; set; }    // yyyy-MM-dd (hora de la escuela)
    public string? LocalTime { get; set; }    // HH:mm:ss
    public bool? IsLate { get; set; }         // solo en entradas
}

public class StudentHistoryDto
{
    public StudentDto Student { get; set; } = new();
    public string From { get; set; } = string.Empty;
    public string To { get; set; } = string.Empty;
    public int Total { get; set; }
    public string? Message { get; set; }
    public IReadOnlyList<AttendanceRecordDto> Items { get; set; } = new List<AttendanceRecordDto>();
}

public class ReaderStatusDto
{
    public bool Connected { get; set; }
    public string? DeviceName { get; set; }
    public DateTime? LastSeenUtc { get; set; }
    public string Message { get; set; } = string.Empty;
}
