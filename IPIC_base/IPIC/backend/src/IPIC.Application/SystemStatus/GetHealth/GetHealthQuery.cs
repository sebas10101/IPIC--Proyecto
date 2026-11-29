using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.SystemStatus.GetHealth;

public sealed record GetHealthQuery : IRequest<HealthDto>;
