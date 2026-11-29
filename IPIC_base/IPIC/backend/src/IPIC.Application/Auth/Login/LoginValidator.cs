using FluentValidation;

namespace IPIC.Application.Auth.Login;

public sealed class LoginValidator : AbstractValidator<LoginCommand>
{
    public LoginValidator()
    {
        // Historia 01, escenario 2: un solo mensaje que nombra los campos faltantes.
        RuleFor(x => x).Custom((command, context) =>
        {
            var missing = new List<string>();
            if (string.IsNullOrWhiteSpace(command.Username)) missing.Add("usuario");
            if (string.IsNullOrWhiteSpace(command.Password)) missing.Add("contraseña");

            if (missing.Count > 0)
                context.AddFailure($"Completa los campos obligatorios: {string.Join(" y ", missing)}.");
        });
    }
}
