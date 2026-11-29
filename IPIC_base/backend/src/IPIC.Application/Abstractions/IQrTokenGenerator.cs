namespace IPIC.Application.Abstractions;

public interface IQrTokenGenerator
{
    /// <summary>Token que se convierte en el código QR del alumno (estático: no expira).</summary>
    string Generate(Guid studentId);
}
