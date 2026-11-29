namespace IPIC.Application.DTOs;

/// <summary>Filtros comunes de los reportes. Sin fechas: últimos 30 días.</summary>
public class ReportQuery
{
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public string? Specialty { get; set; }
    public int? Semester { get; set; }
}

// ---------- Reporte de asistencia ----------

public class AttendanceReportDto
{
    public string From { get; set; } = string.Empty;          // yyyy-MM-dd
    public string To { get; set; } = string.Empty;            // yyyy-MM-dd
    public string? Specialty { get; set; }
    public int? Semester { get; set; }
    public string? Message { get; set; }
    public ReportSummaryDto Summary { get; set; } = new();
    public IReadOnlyList<DailyReportDto> Daily { get; set; } = new List<DailyReportDto>();
    public IReadOnlyList<ReportGroupDto> BySpecialty { get; set; } = new List<ReportGroupDto>();
    public IReadOnlyList<ReportGroupDto> BySemester { get; set; } = new List<ReportGroupDto>();
    public IReadOnlyList<StudentReportRowDto> Students { get; set; } = new List<StudentReportRowDto>();
}

public class ReportSummaryDto
{
    public int SchoolDays { get; set; }          // días hábiles con actividad escolar
    public int TotalStudents { get; set; }
    public int Presences { get; set; }           // suma de (alumno, día) con asistencia
    public int Lates { get; set; }
    public int Absences { get; set; }
    public int ManualRecords { get; set; }
    public double AttendancePercent { get; set; }
}

public class DailyReportDto
{
    public string Date { get; set; } = string.Empty;
    public int Present { get; set; }
    public int Lates { get; set; }
    public int Absences { get; set; }
    public int ManualRecords { get; set; }
}

public class ReportGroupDto
{
    public string Label { get; set; } = string.Empty;
    public int Students { get; set; }
    public int Presences { get; set; }
    public int Lates { get; set; }
    public int Absences { get; set; }
    public double AttendancePercent { get; set; }
}

public class StudentReportRowDto
{
    public Guid StudentId { get; set; }
    public string Matricula { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public int Semester { get; set; }
    public int DaysPresent { get; set; }
    public int Lates { get; set; }
    public int Absences { get; set; }
    public int ManualRecords { get; set; }
    public double AttendancePercent { get; set; }
}

// ---------- Reporte de incidencias ----------

public class IncidentReportDto
{
    public string From { get; set; } = string.Empty;
    public string To { get; set; } = string.Empty;
    public string? Specialty { get; set; }
    public int? Semester { get; set; }
    public string? Message { get; set; }
    public int Total { get; set; }
    public int Pending { get; set; }
    public int Attended { get; set; }
    public IReadOnlyList<CountByLabelDto> ByType { get; set; } = new List<CountByLabelDto>();
    public IReadOnlyList<CountByLabelDto> BySeverity { get; set; } = new List<CountByLabelDto>();
    public IReadOnlyList<StudentIncidentCountDto> TopStudents { get; set; } = new List<StudentIncidentCountDto>();
}

public class CountByLabelDto
{
    public string Label { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class StudentIncidentCountDto
{
    public string Matricula { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public int Count { get; set; }
}

// ---------- Archivo exportado ----------

public class ReportFileDto
{
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public byte[] Content { get; set; } = Array.Empty<byte>();
}
