using IPIC.Application.Common;
using IPIC.Application.DTOs;
using IPIC.Domain.Rules;
using MediatR;

namespace IPIC.Application.Menu.GetUserMenu;

public sealed class GetUserMenuHandler : IRequestHandler<GetUserMenuQuery, UserMenuDto>
{
    public Task<UserMenuDto> Handle(GetUserMenuQuery query, CancellationToken cancellationToken)
    {
        var role = RoleCatalog.Find(query.Role)
            ?? throw new BusinessException("Tu perfil no está reconocido. Solicita asistencia al administrador.", 403);

        return Task.FromResult(new UserMenuDto { Role = role.Name, Items = role.Menu.ToDtos() });
    }
}
