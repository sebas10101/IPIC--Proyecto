using System.Text.RegularExpressions;

namespace IPIC.Domain.Rules;

public static partial class CredentialRules
{
    public static bool IsValidUsername(string? username) =>
        UsernameRegex().IsMatch((username ?? string.Empty).Trim());

    public static bool IsStrongPassword(string? password) =>
        !string.IsNullOrEmpty(password) &&
        password.Length >= 8 &&
        password.Any(char.IsLetter) &&
        password.Any(char.IsDigit);

    [GeneratedRegex("^[a-zA-Z0-9._-]{4,30}$")]
    private static partial Regex UsernameRegex();
}
