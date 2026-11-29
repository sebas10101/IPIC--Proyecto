using IPIC.Domain.Entities;

namespace IPIC.Application.Students.Shared;

internal static class StudentStatusFilter
{
    public const string InvalidMessage = "El estado indicado no es válido (Activo, Inactivo o Baja).";

    public static bool IsValid(string? text) => string.IsNullOrWhiteSpace(text) || Parse(text) is not null;

    public static StudentStatus? Parse(string? text) =>
        Enum.TryParse<StudentStatus>(text?.Trim(), true, out var status) && Enum.IsDefined(status) ? status : null;
}
