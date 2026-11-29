using IPIC.Application.Common;
using IPIC.Application.DTOs;
using IPIC.Domain.Rules;
using MediatR;

namespace IPIC.Application.Users.ListRoles;

public sealed class ListRolesHandler : IRequestHandler<ListRolesQuery, IReadOnlyList<RoleDefinitionDto>>
{
    public Task<IReadOnlyList<RoleDefinitionDto>> Handle(ListRolesQuery query, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<RoleDefinitionDto>>(RoleCatalog.All
            .Select(r => new RoleDefinitionDto { Name = r.Name, Description = r.Description, Menu = r.Menu.ToDtos() })
            .ToList());
}
