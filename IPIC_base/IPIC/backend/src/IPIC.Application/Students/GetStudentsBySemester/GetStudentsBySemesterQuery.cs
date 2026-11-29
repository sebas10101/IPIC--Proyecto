using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Students.GetStudentsBySemester;

public sealed record GetStudentsBySemesterQuery(string? Specialty, string? Status, int? Semester)
    : IRequest<IReadOnlyList<SemesterGroupDto>>;
