using IPIC.Application.Abstractions;
using IPIC.Application.Common;
using IPIC.Domain.Repositories;
using IPIC.Infrastructure.Hosting;
using IPIC.Infrastructure.Persistence;
using IPIC.Infrastructure.Readers;
using IPIC.Infrastructure.Reports;
using IPIC.Infrastructure.Repositories;
using IPIC.Infrastructure.Security;
using IPIC.Infrastructure.Seed;
using IPIC.Infrastructure.Time;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace IPIC.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Reglas de negocio configurables (sección "School" de appsettings.json).
        services.AddSingleton(configuration.GetSection("School").Get<SchoolSettings>() ?? new SchoolSettings());

        AddPersistence(services, configuration);
        AddSecurity(services);

        services.AddSingleton<ISchoolClock, SchoolClock>();
        services.AddSingleton<IReaderStatusService, ReaderStatusService>();
        services.AddSingleton<IAppEnvironment, HostAppEnvironment>();

        // Un exportador por formato.
        services.AddSingleton<IAttendanceReportExporter, PdfAttendanceReportExporter>();
        services.AddSingleton<IAttendanceReportExporter, ExcelAttendanceReportExporter>();

        return services;
    }

    private static void AddPersistence(IServiceCollection services, IConfiguration configuration)
    {
        // SQLite: por defecto en Data/ipic.db dentro del proyecto de la API
        // (se puede sustituir con ConnectionStrings:Default).
        services.AddDbContext<IpicDbContext>((provider, options) =>
        {
            var connectionString = configuration.GetConnectionString("Default");

            if (connectionString is null)
            {
                var root = provider.GetRequiredService<IHostEnvironment>().ContentRootPath;
                var dataDirectory = Directory.CreateDirectory(Path.Combine(root, "Data"));
                connectionString = $"Data Source={Path.Combine(dataDirectory.FullName, "ipic.db")}";
            }

            options.UseSqlite(connectionString);
        });

        services.AddSingleton<DatabaseHealth>();
        services.AddSingleton<IDatabaseStatus>(p => p.GetRequiredService<DatabaseHealth>());
        services.AddSingleton<IDatabaseOutageSimulator>(p => p.GetRequiredService<DatabaseHealth>());

        services.AddScoped<IUnidadDeTrabajo, EfUnidadDeTrabajo>();
        services.AddScoped<IUserRepository, EfUserRepository>();
        services.AddScoped<IStudentRepository, EfStudentRepository>();
        services.AddScoped<IAttendanceRepository, EfAttendanceRepository>();
        services.AddScoped<IIncidentResolutionRepository, EfIncidentResolutionRepository>();

        services.AddScoped<DemoDataSeeder>();
    }

    private static void AddSecurity(IServiceCollection services)
    {
        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddSingleton<ISessionTokenGenerator, JwtSessionTokenGenerator>();
        services.AddSingleton<ITokenRevocationStore, InMemoryTokenRevocationStore>();
        services.AddSingleton<ILoginAttemptTracker, InMemoryLoginAttemptTracker>();

        services.AddSingleton<QrTokenService>();
        services.AddSingleton<IQrTokenGenerator>(p => p.GetRequiredService<QrTokenService>());
        services.AddSingleton<IQrTokenValidator>(p => p.GetRequiredService<QrTokenService>());
    }
}
