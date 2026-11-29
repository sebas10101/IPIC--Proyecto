using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Auth.RegisterStudent;

public sealed record RegisterStudentCommand : IRequest<RegisteredStudentDto>
{
    public string FullName { get; init; } = string.Empty;
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;

    // "Computación" o "Ejecutivo Bilingüe"
    public string Specialty { get; init; } = string.Empty;
    public int Semester { get; init; }

    // Letra del grupo: "A" o "B" (se guarda junto al semestre, p. ej. "5A").
    public string Group { get; init; } = string.Empty;

    public string TutorPhone { get; init; } = string.Empty;
    public string InstitutionalEmail { get; init; } = string.Empty;
}
