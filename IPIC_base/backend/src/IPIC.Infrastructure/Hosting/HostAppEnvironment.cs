using IPIC.Application.Abstractions;
using Microsoft.Extensions.Hosting;

namespace IPIC.Infrastructure.Hosting;

public sealed class HostAppEnvironment(IHostEnvironment environment) : IAppEnvironment
{
    public bool IsDevelopment => environment.IsDevelopment();
}
