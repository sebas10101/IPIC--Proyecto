using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Qr.GetMyQr;

public sealed record GetMyQrQuery(Guid StudentId) : IRequest<QrResponseDto>;
