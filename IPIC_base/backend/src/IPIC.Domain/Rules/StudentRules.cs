namespace IPIC.Domain.Rules;

public static class StudentRules
{
    public const int MaxSemester = 6;

    // Únicas especialidades que ofrece la preparatoria.
    public const string SpecialtyComputacion = "Computación";
    public const string SpecialtyBilingue = "Ejecutivo Bilingüe";

    public static IReadOnlyList<string> Specialties { get; } = [SpecialtyComputacion, SpecialtyBilingue];

    public static IReadOnlyList<string> Groups { get; } = ["A", "B"];

    public static bool IsValidSemester(int semester) => semester is >= 1 and <= MaxSemester;

    /// <summary>Nombre oficial de la especialidad (ignora acentos y mayúsculas), o null si no existe.</summary>
    public static string? FindSpecialty(string? text) =>
        Specialties.FirstOrDefault(s => TextNormalizer.Normalize(s) == TextNormalizer.Normalize(text));
}
