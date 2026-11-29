using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Users.ListUsers;

public sealed record ListUsersQuery(string? Search, string? Role, bool? IsActive) : IRequest<IReadOnlyList<UserDto>>;
