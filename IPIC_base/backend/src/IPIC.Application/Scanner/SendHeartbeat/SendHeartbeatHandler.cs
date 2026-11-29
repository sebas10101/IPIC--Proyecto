using IPIC.Application.Abstractions;
using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Scanner.SendHeartbeat;

public sealed class SendHeartbeatHandler(IReaderStatusService reader) : IRequestHandler<SendHeartbeatCommand, ReaderStatusDto>
{
    public Task<ReaderStatusDto> Handle(SendHeartbeatCommand command, CancellationToken cancellationToken)
    {
        reader.Touch(command.DeviceName);
        return Task.FromResult(reader.GetStatus());
    }
}
