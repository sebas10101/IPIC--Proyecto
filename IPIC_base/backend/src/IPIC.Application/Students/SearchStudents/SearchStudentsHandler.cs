using IPIC.Application.Students.Shared;
using IPIC.Application.DTOs;
using IPIC.Domain.Repositories;
using MediatR;

namespace IPIC.Application.Students.SearchStudents;

public sealed class SearchStudentsHandler(IStudentRepository students, ITodayMovementsReader movements)
    : IRequestHandler<SearchStudentsQuery, PagedResult<StudentDto>>
{
    public async Task<PagedResult<StudentDto>> Handle(SearchStudentsQuery query, CancellationToken cancellationToken)
    {
        var f = query.Filters;
        var all = await students.GetAllAsync(cancellationToken);
        var filtered = StudentFilter
            .Apply(all, f.Search, f.Matricula, f.Specialty, StudentStatusFilter.Parse(f.Status), f.Semester)
            .OrderBy(s => s.Matricula)
            .ToList();

        var pageSize = Math.Clamp(f.PageSize, 1, 100);
        var page = Math.Max(f.Page, 1);
        var lastToday = await movements.GetLastByStudentAsync(cancellationToken);

        return new PagedResult<StudentDto>
        {
            Items = filtered.Skip((page - 1) * pageSize).Take(pageSize).Select(s => s.ToDto(lastToday)).ToList(),
            Total = filtered.Count,
            Page = page,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling(filtered.Count / (double)pageSize),
            Message = filtered.Count == 0 ? "No se encontraron resultados para la búsqueda." : null
        };
    }
}
