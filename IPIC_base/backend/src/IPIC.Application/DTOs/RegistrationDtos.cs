namespace IPIC.Application.DTOs;

public class RegisteredStudentDto
{
    public string Matricula { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public int Semester { get; set; }
    public string Group { get; set; } = string.Empty;
}

/// <summary>Datos escolares del alumno con sesión iniciada ("Mis datos").</summary>
public class StudentProfileDto
{
    public Guid StudentId { get; set; }
    public string Matricula { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public int Semester { get; set; }
    public string Group { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? TutorPhone { get; set; }
    public string? InstitutionalEmail { get; set; }
}
