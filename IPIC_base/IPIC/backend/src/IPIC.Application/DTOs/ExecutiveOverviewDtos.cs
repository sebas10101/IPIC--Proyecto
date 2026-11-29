using IPIC.Domain.Rules;

namespace IPIC.Application.DTOs;

/// <summary>Datos de apoyo del panel directivo: estado de cada alumno hoy, resumen por semestre y casos prioritarios.</summary>
public class ExecutiveOverviewDto
{
    public string Date { get; set; } = string.Empty;           // día local yyyy-MM-dd
    public bool HasData { get; set; }
    public string? Message { get; set; }
    public double? PunctualityPercent { get; set; }            // null si hoy nadie ha entrado
    public double? CompleteRecordsPercent { get; set; }        // alumnos con entrada y salida / presentes
    public IReadOnlyList<SemesterOverviewDto> BySemester { get; set; } = new List<SemesterOverviewDto>();
    public IReadOnlyList<StudentDayStatusDto> Students { get; set; } = new List<StudentDayStatusDto>();
    public IReadOnlyList<PriorityCaseDto> Priority { get; set; } = new List<PriorityCaseDto>();
}

public class SemesterOverviewDto
{
    public int Semester { get; set; }
    public int Total { get; set; }
    public int Lates { get; set; }
    public int Incidents { get; set; }
}

public class StudentDayStatusDto
{
    public Guid StudentId { get; set; }
    public string Matricula { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public int Semester { get; set; }
    public string State { get; set; } = StudentDayStates.NoRecord;
}

public class PriorityCaseDto
{
    public string IncidentId { get; set; } = string.Empty;
    public string Matricula { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public int Semester { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;          // Alta | Media | Baja
}
