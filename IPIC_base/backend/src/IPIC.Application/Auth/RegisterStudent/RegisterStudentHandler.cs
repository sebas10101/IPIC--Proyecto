using IPIC.Application.Abstractions;
using IPIC.Application.Common;
using IPIC.Application.DTOs;
using IPIC.Domain.Entities;
using IPIC.Domain.Exceptions;
using IPIC.Domain.Repositories;
using IPIC.Domain.Rules;
using MediatR;

namespace IPIC.Application.Auth.RegisterStudent;

public sealed class RegisterStudentHandler(
    IStudentRepository students,
    IUserRepository users,
    IUnidadDeTrabajo unitOfWork,
    IPasswordHasher hasher,
    ISchoolClock clock) : IRequestHandler<RegisterStudentCommand, RegisteredStudentDto>
{
    public async Task<RegisteredStudentDto> Handle(RegisterStudentCommand command, CancellationToken cancellationToken)
    {
        try
        {
            RegisteredStudentDto? registered = null;

            // Alumno y cuenta se crean juntos o no se crea ninguno.
            await unitOfWork.ExecuteInTransactionAsync(
                async ct => registered = await RegisterAsync(command, ct), cancellationToken);

            return registered!;
        }
        catch (DataSourceUnavailableException)
        {
            throw new BusinessException(
                "No es posible registrar la cuenta porque no hay conexión con la base de datos institucional.", 503);
        }
    }

    private async Task<RegisteredStudentDto> RegisterAsync(RegisterStudentCommand command, CancellationToken ct)
    {
        var username = command.Username.Trim();

        if (await users.GetByUsernameAsync(username, ct) is not null)
            throw new BusinessException("Ya existe un usuario con ese nombre de usuario.", 409);

        var student = new Student
        {
            StudentId = Guid.NewGuid(),
            Matricula = await NextEnrollmentAsync(command.Semester, ct),
            FullName = command.FullName.Trim(),
            Specialty = StudentRules.FindSpecialty(command.Specialty)!,
            Semester = command.Semester,
            Group = $"{command.Semester}{command.Group.Trim().ToUpperInvariant()}",
            Status = StudentStatus.Activo,
            TutorPhone = new string(command.TutorPhone.Where(char.IsDigit).ToArray()),
            InstitutionalEmail = command.InstitutionalEmail.Trim()
        };

        await students.AddAsync(student, ct);
        await users.AddAsync(new User
        {
            FullName = student.FullName,
            Username = username,
            PasswordHash = hasher.Hash(command.Password),
            Role = RoleNames.Alumno,
            StudentId = student.StudentId,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        }, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return new RegisteredStudentDto
        {
            Matricula = student.Matricula,
            FullName = student.FullName,
            Username = username,
            Specialty = student.Specialty,
            Semester = student.Semester,
            Group = student.Group
        };
    }

    // Año de ingreso + consecutivo de 3 dígitos.
    private async Task<string> NextEnrollmentAsync(int semester, CancellationToken ct)
    {
        var next = (await students.GetAllAsync(ct))
            .Select(s => s.Matricula.Length >= 3 && int.TryParse(s.Matricula[^3..], out var n) ? n : 0)
            .DefaultIfEmpty(0)
            .Max() + 1;

        return $"{clock.LocalToday.Year - (semester - 1) / 2}{next:D3}";
    }
}
