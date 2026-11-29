namespace IPIC.Application.DTOs;

public class DashboardDto
{
    public string Role { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;       // día local yyyy-MM-dd
    public int TotalActiveStudents { get; set; }
    public int PresentToday { get; set; }
    public int InsideNow { get; set; }
    public int ExitedToday { get; set; }
    public int LateToday { get; set; }
    public int AbsentToday { get; set; }
    public bool AbsencesFinal { get; set; }                 // false = aún es temprano para contar ausencias de hoy
    public bool HasData { get; set; }
    public string? Message { get; set; }
    public ReaderStatusDto Reader { get; set; } = new();
    public IReadOnlyList<SpecialtyStatDto> BySpecialty { get; set; } = new List<SpecialtyStatDto>();
}

public class SpecialtyStatDto
{
    public string Specialty { get; set; } = string.Empty;
    public int Total { get; set; }
    public int Present { get; set; }
}

public class StudentDashboardDto
{
    public StudentDto Student { get; set; } = new();
    public AttendanceRecordDto? LastMovement { get; set; }
}
