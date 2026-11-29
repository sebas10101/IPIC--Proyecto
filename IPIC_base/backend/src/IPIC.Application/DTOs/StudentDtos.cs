namespace IPIC.Application.DTOs;

public class StudentDto
{
    public Guid StudentId { get; set; }
    public string Matricula { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public int Semester { get; set; }
    public string Group { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;       // Activo | Inactivo | Baja
    public string TodayState { get; set; } = string.Empty;   // Dentro | Fuera | SinRegistro
    public DateTime? LastMovement { get; set; }
}
