namespace IPIC.Domain.Entities;

public enum StudentStatus
{
    Activo = 1,
    Inactivo = 2,
    Baja = 3
}

public class Student
{
    public Guid StudentId { get; set; }
    public string Matricula { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public int Semester { get; set; }
    public string Group { get; set; } = string.Empty;
    public StudentStatus Status { get; set; } = StudentStatus.Activo;

    // Datos de contacto (se muestran en "Mis datos" del alumno).
    public string? TutorPhone { get; set; }
    public string? InstitutionalEmail { get; set; }
}
