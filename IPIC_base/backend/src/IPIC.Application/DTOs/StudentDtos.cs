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

public class StudentSearchQuery
{
    public string? Search { get; set; }       // nombre o parte del nombre (o matrícula)
    public string? Matricula { get; set; }
    public string? Specialty { get; set; }
    public string? Status { get; set; }
    public int? Semester { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; set; } = new List<T>();
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public string? Message { get; set; }
}

public class SemesterGroupDto
{
    public int Semester { get; set; }
    public int Count { get; set; }
    public string? Message { get; set; }
    public IReadOnlyList<StudentDto> Students { get; set; } = new List<StudentDto>();
}

public class StudentFiltersDto
{
    public IReadOnlyList<string> Specialties { get; set; } = new List<string>();
    public IReadOnlyList<int> Semesters { get; set; } = new List<int>();
    public IReadOnlyList<string> Statuses { get; set; } = new List<string>();
}
