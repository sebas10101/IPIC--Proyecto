using IPIC.Application.Abstractions;
using IPIC.Application.Common;
using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.Scanner.GetReaderStatus;

public sealed class GetReaderStatusHandler(IReaderStatusService reader) : IRequestHandler<GetReaderStatusQuery, ReaderStatusDto>
{
    public Task<ReaderStatusDto> Handle(GetReaderStatusQuery query, CancellationToken cancellationToken)
    {
        var status = reader.GetStatus();

        if (query.Require && !status.Connected)
            throw new BusinessException(status.Message, 503);

        return Task.FromResult(status);
    }
}
