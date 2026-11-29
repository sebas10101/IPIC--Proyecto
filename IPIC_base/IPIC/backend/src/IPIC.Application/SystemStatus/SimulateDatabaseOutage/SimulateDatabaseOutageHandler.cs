using IPIC.Application.Abstractions;
using IPIC.Application.Common;
using IPIC.Application.DTOs;
using MediatR;

namespace IPIC.Application.SystemStatus.SimulateDatabaseOutage;

/// <summary>Historia 15: simula la caída de la base (solo en desarrollo).</summary>
public sealed class SimulateDatabaseOutageHandler(IDatabaseOutageSimulator simulator, IAppEnvironment environment)
    : IRequestHandler<SimulateDatabaseOutageCommand, DatabaseOutageDto>
{
    public Task<DatabaseOutageDto> Handle(SimulateDatabaseOutageCommand command, CancellationToken cancellationToken)
    {
        if (!environment.IsDevelopment)
            throw new BusinessException("Recurso no encontrado.", 404);

        simulator.SetAvailable(!command.Down);
        return Task.FromResult(new DatabaseOutageDto { Database = command.Down ? "Down" : "Up" });
    }
}
