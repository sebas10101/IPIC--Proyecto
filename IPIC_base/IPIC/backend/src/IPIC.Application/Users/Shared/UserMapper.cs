using IPIC.Application.DTOs;
using IPIC.Domain.Entities;

namespace IPIC.Application.Users.Shared;

internal static class UserMapper
{
    public static UserDto ToDto(this User user, string? matricula) => new()
    {
        Id = user.Id,
        FullName = user.FullName,
        Username = user.Username,
        Role = user.Role,
        IsActive = user.IsActive,
        StudentId = user.StudentId == Guid.Empty ? null : user.StudentId,
        Matricula = matricula,
        CreatedAtUtc = user.CreatedAtUtc
    };
}
