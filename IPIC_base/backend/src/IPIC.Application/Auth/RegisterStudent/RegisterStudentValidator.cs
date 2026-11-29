using System.Text.RegularExpressions;
using IPIC.Domain.Rules;
using FluentValidation;

namespace IPIC.Application.Auth.RegisterStudent;

public sealed partial class RegisterStudentValidator : AbstractValidator<RegisterStudentCommand>
{
    public RegisterStudentValidator()
    {
        RuleFor(x => x.FullName)
            .Must(v => (v ?? string.Empty).Trim().Length is >= 3 and <= 120)
            .WithMessage("El nombre completo es obligatorio (de 3 a 120 caracteres).");

        RuleFor(x => x.Username)
            .Must(CredentialRules.IsValidUsername)
            .WithMessage("El usuario debe tener de 4 a 30 caracteres (letras, números, punto, guion o guion bajo).");

        RuleFor(x => x.Password)
            .Must(CredentialRules.IsStrongPassword)
            .WithMessage("La contraseña debe tener al menos 8 caracteres, con letras y números.");

        RuleFor(x => x.Specialty)
            .Must(v => StudentRules.FindSpecialty(v) is not null)
            .WithMessage("Selecciona una especialidad válida (Computación o Ejecutivo Bilingüe).");

        RuleFor(x => x.Semester)
            .Must(StudentRules.IsValidSemester)
            .WithMessage($"El semestre debe estar entre 1 y {StudentRules.MaxSemester}.");

        RuleFor(x => x.Group)
            .Must(v => StudentRules.Groups.Contains((v ?? string.Empty).Trim().ToUpperInvariant()))
            .WithMessage("Selecciona un grupo válido (A o B).");

        RuleFor(x => x.TutorPhone)
            .Must(v => (v ?? string.Empty).Count(char.IsDigit) == 10)
            .WithMessage("El teléfono del tutor debe tener 10 dígitos.");

        RuleFor(x => x.InstitutionalEmail)
            .Must(v => (v ?? string.Empty).Trim() is var email && email.Length <= 120 && EmailRegex().IsMatch(email))
            .WithMessage("Ingresa un correo institucional válido.");
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();
}
