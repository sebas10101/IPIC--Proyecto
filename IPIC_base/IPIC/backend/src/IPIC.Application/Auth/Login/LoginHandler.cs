using IPIC.Application.Abstractions;
using IPIC.Application.Common;
using IPIC.Application.DTOs;
using IPIC.Domain.Entities;
using IPIC.Domain.Exceptions;
using IPIC.Domain.Repositories;
using MediatR;

namespace IPIC.Application.Auth.Login;

public sealed class LoginHandler(
    IUserRepository users,
    IPasswordHasher hasher,
    ILoginAttemptTracker attempts,
    ISessionTokenGenerator tokens,
    SchoolSettings settings) : IRequestHandler<LoginCommand, LoginResponseDto>
{
    public async Task<LoginResponseDto> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        var username = command.Username.Trim();

        // Historia 01, escenario 3: cuenta bloqueada temporalmente.
        var lockSeconds = attempts.GetLockSeconds(username);
        if (lockSeconds > 0)
            throw Locked(lockSeconds);

        var user = await FindUserAsync(username, cancellationToken);

        if (user is null || !hasher.Verify(command.Password, user.PasswordHash))
            throw FailedAttempt(username, new BusinessException("Usuario o contraseña incorrectos", 401));

        if (!user.IsActive)
            throw new BusinessException("Tu cuenta está desactivada. Contacta al administrador.", 403);

        if (!string.IsNullOrWhiteSpace(command.Profile) &&
            !string.Equals(command.Profile.Trim(), user.Role, StringComparison.OrdinalIgnoreCase))
        {
            throw FailedAttempt(username,
                new BusinessException("El perfil seleccionado no coincide con el asignado a tu cuenta", 403));
        }

        attempts.Reset(username);

        return new LoginResponseDto
        {
            Token = tokens.Generate(user),
            Role = user.Role,
            FullName = user.FullName
        };
    }

    private async Task<User?> FindUserAsync(string username, CancellationToken ct)
    {
        try
        {
            return await users.GetByUsernameAsync(username, ct);
        }
        catch (DataSourceUnavailableException)
        {
            // Historia 01, escenario 4
            throw new BusinessException(
                "No es posible validar las credenciales porque no hay conexión con la base de datos institucional.", 503);
        }
    }

    private BusinessException FailedAttempt(string username, BusinessException error) =>
        attempts.RegisterFailure(username) == 0 ? Locked(settings.LockoutMinutes * 60) : error;

    private static BusinessException Locked(int seconds)
    {
        var minutes = Math.Max(1, (int)Math.Ceiling(seconds / 60.0));
        return new BusinessException(
            $"Acceso bloqueado temporalmente por intentos fallidos. Intenta de nuevo en {minutes} minuto(s).", 423)
        {
            RetryAfterSeconds = seconds
        };
    }
}
