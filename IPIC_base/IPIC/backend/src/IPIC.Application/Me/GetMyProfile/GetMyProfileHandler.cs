using IPIC.Application.Common;
using IPIC.Application.DTOs;
using IPIC.Domain.Repositories;
using MediatR;

namespace IPIC.Application.Me.GetMyProfile;

public sealed class GetMyProfileHandler(IStudentRepository students) : IRequestHandler<GetMyProfileQuery, StudentProfileDto>
{
    public async Task<StudentProfileDto> Handle(GetMyProfileQuery query, CancellationToken cancellationToken)
    {
        var student = query.StudentId == Guid.Empty
            ? null
            : await students.GetByIdAsync(query.StudentId, cancellationToken);

        if (student is null)
            throw new BusinessException("No se encontró el alumno asociado a tu cuenta.", 404);

        return new StudentProfileDto
        {
            StudentId = student.StudentId,
            Matricula = student.Matricula,
            FullName = student.FullName,
            Username = query.Username,
            Specialty = student.Specialty,
            Semester = student.Semester,
            Group = student.Group,
            Status = student.Status.ToString(),
            TutorPhone = student.TutorPhone,
            InstitutionalEmail = student.InstitutionalEmail
        };
    }
}
