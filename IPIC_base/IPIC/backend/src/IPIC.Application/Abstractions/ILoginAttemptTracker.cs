namespace IPIC.Application.Abstractions;

/// <summary>Intentos fallidos de inicio de sesión y bloqueo temporal (historia 01).</summary>
public interface ILoginAttemptTracker
{
    /// <summary>Segundos restantes de bloqueo (0 si no está bloqueado).</summary>
    int GetLockSeconds(string username);

    /// <summary>Registra un fallo y devuelve los intentos restantes (0 = quedó bloqueado).</summary>
    int RegisterFailure(string username);

    void Reset(string username);
}
