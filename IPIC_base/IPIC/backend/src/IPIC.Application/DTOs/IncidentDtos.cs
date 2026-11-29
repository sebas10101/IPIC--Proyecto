using IPIC.Domain.Rules;

namespace IPIC.Application.DTOs;

public class IncidentDto
{
    public string Id { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;   // Alta | Media | Baja
    public Guid StudentId { get; set; }
    public string Matricula { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public int Semester { get; set; }
    public string Date { get; set; } = string.Empty;       // yyyy-MM-dd
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = IncidentStatuses.Pending;      // Pendiente | Atendida
    public string? ResolvedBy { get; set; }
    public DateTime? ResolvedAtUtc { get; set; }
    public string? Note { get; set; }
}

public class IncidentListDto
{
    public int Total { get; set; }
    public int Pending { get; set; }
    public string From { get; set; } = string.Empty;
    public string To { get; set; } = string.Empty;
    public string? Message { get; set; }
    public IReadOnlyList<IncidentDto> Items { get; set; } = new List<IncidentDto>();
}

public class ResolveIncidentRequest
{
    public string? Note { get; set; }
}
