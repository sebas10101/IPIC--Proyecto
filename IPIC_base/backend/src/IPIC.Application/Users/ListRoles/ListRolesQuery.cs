using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Users.ListRoles;

public sealed record ListRolesQuery : IRequest<IReadOnlyList<RoleDefinitionDto>>;
