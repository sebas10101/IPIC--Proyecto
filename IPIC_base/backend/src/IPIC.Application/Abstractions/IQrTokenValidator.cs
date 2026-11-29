namespace IPIC.Application.Abstractions;

public interface IQrTokenValidator
{
    /// <summary>Devuelve el StudentId del QR, o Guid.Empty si es inválido (no lanza).</summary>
    Guid Validate(string token);
}
