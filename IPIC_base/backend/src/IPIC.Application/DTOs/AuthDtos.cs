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
