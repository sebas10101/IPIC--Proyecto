using IPIC.Application.DTOs;
using IPIC.Domain.Entities;

namespace IPIC.Application.Incidents.Detection;

internal static class IncidentFactory
{
    public static IncidentDto Create(Student student, string id, string type, string severity, DateOnly day, string description) =>
        new()
        {
            Id = id,
            Type = type,
            Severity = severity,
            StudentId = student.StudentId,
            Matricula = student.Matricula,
            StudentName = student.FullName,
            Specialty = student.Specialty,
            Semester = student.Semester,
            Date = day.ToString("yyyy-MM-dd"),
            Description = description
        };
}
