using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Scanner.SendHeartbeat;

public sealed record SendHeartbeatCommand(string DeviceName) : IRequest<ReaderStatusDto>;
