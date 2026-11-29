namespace IPIC.Application.Common;

/// <summary>Error de negocio esperado. El middleware lo convierte en { "message": ... } con el estado indicado.</summary>
public sealed class BusinessException(string message, int status = 400) : Exception(message)
{
    public int Status { get; } = status;

    /// <summary>Si tiene valor, la respuesta incluye el encabezado Retry-After.</summary>
    public int? RetryAfterSeconds { get; init; }
}
