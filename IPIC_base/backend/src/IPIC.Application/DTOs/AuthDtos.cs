namespace IPIC.Application.DTOs;

public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
}

public class MessageDto
{
    public string Message { get; set; } = string.Empty;
}

public class QrResponseDto
{
    public string QrToken { get; set; } = string.Empty;
    public bool IsStatic { get; set; } = true;
    public int? ExpiresInSeconds { get; set; }
}

public class UserMenuDto
{
    public string Role { get; set; } = string.Empty;
    public IReadOnlyList<MenuItemDto> Items { get; set; } = new List<MenuItemDto>();
}

public class HealthDto
{
    public string Status { get; set; } = string.Empty;
    public string Database { get; set; } = string.Empty;
    public DateTime TimeUtc { get; set; }
}

public class DatabaseOutageDto
{
    public string Database { get; set; } = string.Empty;
}
