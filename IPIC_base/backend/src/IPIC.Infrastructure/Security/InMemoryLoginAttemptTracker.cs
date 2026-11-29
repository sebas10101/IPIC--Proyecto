using System.Collections.Concurrent;
using IPIC.Application.Abstractions;
using IPIC.Application.Common;

namespace IPIC.Infrastructure.Security;

/// <summary>Cuenta intentos fallidos de login por usuario y bloquea temporalmente (historia 01).</summary>
public sealed class InMemoryLoginAttemptTracker : ILoginAttemptTracker
{
    private class Entry
    {
        public int Failures;
        public DateTime? LockedUntilUtc;
    }

    private readonly ConcurrentDictionary<string, Entry> _entries = new();
    private readonly SchoolSettings _settings;

    public InMemoryLoginAttemptTracker(SchoolSettings settings)
    {
        _settings = settings;
    }

    private static string Key(string username) => (username ?? string.Empty).Trim().ToLowerInvariant();

    /// <summary>Segundos restantes de bloqueo (0 si no está bloqueado).</summary>
    public int GetLockSeconds(string username)
    {
        if (!_entries.TryGetValue(Key(username), out var e)) return 0;

        lock (e)
        {
            if (e.LockedUntilUtc is null) return 0;

            var remaining = e.LockedUntilUtc.Value - DateTime.UtcNow;
            if (remaining <= TimeSpan.Zero)
            {
                e.LockedUntilUtc = null;
                e.Failures = 0;
                return 0;
            }

            return (int)Math.Ceiling(remaining.TotalSeconds);
        }
    }

    /// <summary>Registra un fallo y devuelve los intentos que quedan (0 = quedó bloqueado).</summary>
    public int RegisterFailure(string username)
    {
        var e = _entries.GetOrAdd(Key(username), _ => new Entry());

        lock (e)
        {
            e.Failures++;
            if (e.Failures >= _settings.MaxFailedLogins)
            {
                e.LockedUntilUtc = DateTime.UtcNow.AddMinutes(_settings.LockoutMinutes);
                return 0;
            }

            return _settings.MaxFailedLogins - e.Failures;
        }
    }

    public void Reset(string username) => _entries.TryRemove(Key(username), out _);
}
