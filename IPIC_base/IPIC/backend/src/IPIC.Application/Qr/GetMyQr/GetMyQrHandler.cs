using IPIC.Application.Abstractions;
using IPIC.Application.Common;
using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Qr.GetMyQr;

/// <summary>QR del alumno: estático (no expira), siempre el mismo para el mismo alumno.</summary>
public sealed class GetMyQrHandler(IQrTokenGenerator tokens) : IRequestHandler<GetMyQrQuery, QrResponseDto>
{
    public Task<QrResponseDto> Handle(GetMyQrQuery query, CancellationToken cancellationToken)
    {
        if (query.StudentId == Guid.Empty)
            throw new BusinessException("El usuario no tiene un alumno asociado.", 401);

        return Task.FromResult(new QrResponseDto
        {
            QrToken = tokens.Generate(query.StudentId),
            IsStatic = true,
            ExpiresInSeconds = null
        });
    }
}
