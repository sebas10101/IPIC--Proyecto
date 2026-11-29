namespace IPIC.Application.DTOs;

public class UserDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public Guid? StudentId { get; set; }
    public string? Matricula { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
