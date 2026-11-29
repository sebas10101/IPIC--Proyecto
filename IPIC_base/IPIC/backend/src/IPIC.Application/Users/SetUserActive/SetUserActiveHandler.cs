using IPIC.Application.Common;
using IPIC.Application.Users.Shared;
using IPIC.Application.DTOs;
using IPIC.Domain.Repositories;
using MediatR;

namespace IPIC.Application.Users.SetUserActive;

public sealed class SetUserActiveHandler(IUserRepository users, IStudentRepository students, IUnidadDeTrabajo unitOfWork)
    : IRequestHandler<SetUserActiveCommand, UserDto>
{
    public async Task<UserDto> Handle(SetUserActiveCommand command, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new BusinessException("No se encontró el usuario.", 404);

        if (!command.IsActive && string.Equals(user.Username, command.ActingUsername, StringComparison.OrdinalIgnoreCase))
            throw new BusinessException("No puedes desactivar tu propia cuenta.");

        user.IsActive = command.IsActive;
        users.Update(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var student = user.StudentId == Guid.Empty
            ? null
            : await students.GetByIdAsync(user.StudentId, cancellationToken);

        return user.ToDto(student?.Matricula);
    }
}
