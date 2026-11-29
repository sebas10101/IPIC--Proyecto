using IPIC.Application.Abstractions;
using IPIC.Application.Common;
using IPIC.Application.Users.Shared;
using IPIC.Application.DTOs;
using IPIC.Domain.Entities;
using IPIC.Domain.Repositories;
using IPIC.Domain.Rules;
using MediatR;

namespace IPIC.Application.Users.CreateUser;

public sealed class CreateUserHandler(
    IUserRepository users,
    IStudentRepository students,
    IUnidadDeTrabajo unitOfWork,
    IPasswordHasher hasher) : IRequestHandler<CreateUserCommand, UserDto>
{
    public async Task<UserDto> Handle(CreateUserCommand command, CancellationToken cancellationToken)
    {
        var role = RoleCatalog.Find(command.Role)!.Name;
        var username = command.Username.Trim();

        if (await users.GetByUsernameAsync(username, cancellationToken) is not null)
            throw new BusinessException("Ya existe un usuario con ese nombre de usuario.", 409);

        var student = role == RoleNames.Alumno
            ? await FindFreeStudentAsync(command.Matricula!.Trim(), cancellationToken)
            : null;

        var user = new User
        {
            FullName = command.FullName.Trim(),
            Username = username,
            PasswordHash = hasher.Hash(command.Password),
            Role = role,
            StudentId = student?.StudentId ?? Guid.Empty,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        await users.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return user.ToDto(student?.Matricula);
    }

    private async Task<Student> FindFreeStudentAsync(string matricula, CancellationToken ct)
    {
        var student = await students.GetByMatriculaAsync(matricula, ct)
            ?? throw new BusinessException("No existe un alumno con esa matrícula.", 404);

        if (await users.GetByStudentIdAsync(student.StudentId, ct) is not null)
            throw new BusinessException("Ese alumno ya tiene una cuenta de usuario.", 409);

        return student;
    }
}
