namespace IPIC.Application.DTOs;

public class MenuItemDto
{
    public string Key { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string Route { get; set; } = string.Empty;
}

public class RoleDefinitionDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public IReadOnlyList<MenuItemDto> Menu { get; set; } = new List<MenuItemDto>();
}
