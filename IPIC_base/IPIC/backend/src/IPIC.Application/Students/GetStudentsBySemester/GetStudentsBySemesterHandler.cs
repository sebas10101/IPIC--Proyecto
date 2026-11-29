using IPIC.Application.Students.Shared;
using IPIC.Application.DTOs;
using IPIC.Domain.Repositories;
using IPIC.Domain.Rules;
using MediatR;

namespace IPIC.Application.Students.GetStudentsBySemester;

public sealed class GetStudentsBySemesterHandler(IStudentRepository students, ITodayMovementsReader movements)
    : IRequestHandler<GetStudentsBySemesterQuery, IReadOnlyList<SemesterGroupDto>>
{
    public async Task<IReadOnlyList<SemesterGroupDto>> Handle(GetStudentsBySemesterQuery query, CancellationToken cancellationToken)
    {
        var all = await students.GetAllAsync(cancellationToken);
        var lastToday = await movements.GetLastByStudentAsync(cancellationToken);
        var status = StudentStatusFilter.Parse(query.Status);

        var semesters = query.Semester.HasValue
            ? [query.Semester.Value]
            : Enumerable.Range(1, StudentRules.MaxSemester).ToArray();

        return semesters.Select(semester =>
        {
            var members = StudentFilter.Apply(all, null, null, query.Specialty, status, semester)
                .OrderBy(s => s.Group).ThenBy(s => s.FullName)
                .ToList();

            return new SemesterGroupDto
            {
                Semester = semester,
                Count = members.Count,
                Message = members.Count == 0 ? "No hay alumnos registrados en este semestre." : null,
                Students = members.Select(s => s.ToDto(lastToday)).ToList()
            };
        }).ToList();
    }
}
