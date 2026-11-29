using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Menu.GetUserMenu;

public sealed record GetUserMenuQuery(string? Role) : IRequest<UserMenuDto>;
