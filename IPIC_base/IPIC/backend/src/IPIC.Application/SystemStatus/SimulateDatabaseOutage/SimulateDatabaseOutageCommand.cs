using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.SystemStatus.SimulateDatabaseOutage;

public sealed record SimulateDatabaseOutageCommand(bool Down) : IRequest<DatabaseOutageDto>;
