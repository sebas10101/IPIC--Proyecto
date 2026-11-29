using IPIC.Application.Abstractions;
using IPIC.Application.Common;
using IPIC.Application.DTOs;

namespace IPIC.Infrastructure.Readers;

public sealed class ReaderStatusService : IReaderStatusService
{
    private readonly SchoolSettings _settings;
    private readonly object _lock = new();
    private string? _device;
    private DateTime? _lastSeenUtc;

    public ReaderStatusService(SchoolSettings settings)
    {
        _settings = settings;
    }

    public void Touch(string deviceName)
    {
        lock (_lock)
        {
            _device = deviceName;
            _lastSeenUtc = DateTime.UtcNow;
        }
    }

    public ReaderStatusDto GetStatus()
    {
        lock (_lock)
        {
            var connected = _lastSeenUtc.HasValue &&
                DateTime.UtcNow - _lastSeenUtc.Value <= TimeSpan.FromSeconds(_settings.ReaderTimeoutSeconds);

            return new ReaderStatusDto
            {
                Connected = connected,
                DeviceName = _device,
                LastSeenUtc = _lastSeenUtc,
                Message = connected
                    ? "Lector de credenciales conectado."
                    : "El lector de credenciales no está disponible."
            };
        }
    }
}
