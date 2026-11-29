using IPIC.Application.Abstractions;
using IPIC.Application.AttendanceRecords.Shared;
using IPIC.Application.Common;
using IPIC.Application.Students.Shared;
using IPIC.Application.DTOs;
using IPIC.Domain.Repositories;
using MediatR;

namespace IPIC.Application.Dashboard.GetStudentDashboard;

public sealed class GetStudentDashboardHandler(
    IStudentRepository students, ITodayMovementsReader movements, ISchoolClock clock)
    : IRequestHandler<GetStudentDashboardQuery, StudentDashboardDto>
{
    public async Task<StudentDashboardDto> Handle(GetStudentDashboardQuery query, CancellationToken cancellationToken)
    {
        var student = await students.GetByIdAsync(query.StudentId, cancellationToken)
            ?? throw new BusinessException("No se encontró el alumno asociado a tu cuenta.", 404);

        var lastToday = await movements.GetLastByStudentAsync(cancellationToken);

        return new StudentDashboardDto
        {
            Student = student.ToDto(lastToday),
            LastMovement = lastToday.TryGetValue(query.StudentId, out var last) ? last.ToDto(student, clock) : null
        };
    }
}
