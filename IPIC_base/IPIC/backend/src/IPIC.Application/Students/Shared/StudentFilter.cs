using IPIC.Domain.Entities;
using IPIC.Domain.Rules;

namespace IPIC.Application.Students.Shared;

internal static class StudentFilter
{
    public static IEnumerable<Student> Apply(
        IEnumerable<Student> source, string? search, string? matricula,
        string? specialty, StudentStatus? status, int? semester)
    {
        if (!string.IsNullOrWhiteSpace(matricula))
        {
            var value = TextNormalizer.Normalize(matricula);
            source = source.Where(s => TextNormalizer.Normalize(s.Matricula).Contains(value));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = TextNormalizer.Normalize(search);
            source = source.Where(s =>
                TextNormalizer.Normalize(s.FullName).Contains(term) ||
                TextNormalizer.Normalize(s.Matricula).Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(specialty))
        {
            var value = TextNormalizer.Normalize(specialty);
            source = source.Where(s => TextNormalizer.Normalize(s.Specialty) == value);
        }

        if (status.HasValue)
            source = source.Where(s => s.Status == status.Value);

        if (semester.HasValue)
            source = source.Where(s => s.Semester == semester.Value);

        return source;
    }
}
