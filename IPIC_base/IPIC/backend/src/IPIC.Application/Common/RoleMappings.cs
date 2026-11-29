using IPIC.Application.DTOs;
using IPIC.Domain.Rules;

namespace IPIC.Application.Common;

internal static class RoleMappings
{
    public static IReadOnlyList<MenuItemDto> ToDtos(this IReadOnlyList<MenuOption> menu) =>
        menu.Select(m => new MenuItemDto { Key = m.Key, Label = m.Label, Route = m.Route }).ToList();
}
