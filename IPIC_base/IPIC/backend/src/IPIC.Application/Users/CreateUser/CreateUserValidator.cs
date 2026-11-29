using IPIC.Domain.Rules;
using FluentValidation;

namespace IPIC.Application.Users.CreateUser;

public sealed class CreateUserValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.FullName)
            .Must(v => (v ?? string.Empty).Trim().Length >= 3)
            .WithMessage("El nombre completo es obligatorio (mínimo 3 caracteres).");

        RuleFor(x => x.Username)
            .Must(CredentialRules.IsValidUsername)
            .WithMessage("El usuario debe tener de 4 a 30 caracteres (letras, números, punto, guion o guion bajo).");

        RuleFor(x => x.Password)
            .Must(CredentialRules.IsStrongPassword)
            .WithMessage("La contraseña debe tener al menos 8 caracteres, con letras y números.");

        RuleFor(x => x.Role)
            .Must(v => RoleCatalog.Find(v) is not null)
            .WithMessage("El perfil indicado no existe.");

        RuleFor(x => x.Matricula)
            .Must(v => !string.IsNullOrWhiteSpace(v))
            .When(x => RoleCatalog.Find(x.Role)?.Name == RoleNames.Alumno)
            .WithMessage("Para el perfil Alumno debes indicar la matrícula.");
    }
}
