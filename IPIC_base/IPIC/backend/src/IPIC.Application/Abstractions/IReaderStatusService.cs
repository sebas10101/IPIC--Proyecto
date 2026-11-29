using IPIC.Application.DTOs;

namespace IPIC.Application.Abstractions;

/// <summary>Estado del lector de credenciales (historia 02, escenario 5).</summary>
public interface IReaderStatusService
{
    void Touch(string deviceName);
    ReaderStatusDto GetStatus();
}
