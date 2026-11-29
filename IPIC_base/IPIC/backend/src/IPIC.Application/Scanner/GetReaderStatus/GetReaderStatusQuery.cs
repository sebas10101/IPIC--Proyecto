using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Scanner.GetReaderStatus;

/// <param name="Require">true: si el lector está desconectado la consulta falla con 503.</param>
public sealed record GetReaderStatusQuery(bool Require) : IRequest<ReaderStatusDto>;
