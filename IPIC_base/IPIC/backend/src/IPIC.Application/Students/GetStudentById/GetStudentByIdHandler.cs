using IPIC.Application.Common;
using IPIC.Application.Students.Shared;
using IPIC.Application.DTOs;
using IPIC.Domain.Repositories;
using MediatR;

namespace IPIC.Application.Students.GetStudentById;

public sealed class GetStudentByIdHandler(IStudentRepository students, ITodayMovementsReader movements)
    : IRequestHandler<GetStudentByIdQuery, StudentDto>
{
    public async Task<StudentDto> Handle(GetStudentByIdQuery query, CancellationToken cancellationToken)
    {
        var student = await students.GetByIdAsync(query.StudentId, cancellationToken)
            ?? throw new BusinessException("No se encontró el alumno.", 404);

        return student.ToDto(await movements.GetLastByStudentAsync(cancellationToken));
    }
}
