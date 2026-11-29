using IPIC.Application.DTOs;
using IPIC.Domain.Entities;
using IPIC.Domain.Repositories;
using IPIC.Domain.Rules;
using MediatR;

namespace IPIC.Application.Students.GetStudentFilters;

public sealed class GetStudentFiltersHandler(IStudentRepository students)
    : IRequestHandler<GetStudentFiltersQuery, StudentFiltersDto>
{
    public async Task<StudentFiltersDto> Handle(GetStudentFiltersQuery query, CancellationToken cancellationToken)
    {
        var all = await students.GetAllAsync(cancellationToken);

        return new StudentFiltersDto
        {
            Specialties = all.Select(s => s.Specialty).Distinct().OrderBy(x => x).ToList(),
            Semesters = Enumerable.Range(1, StudentRules.MaxSemester).ToList(),
            Statuses = Enum.GetNames<StudentStatus>().ToList()
        };
    }
}
