using System.Data;
using IPIC.Infrastructure.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IPIC.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    /// <summary>Crea el archivo de base de datos y sus tablas si no existen y, opcionalmente, carga datos de ejemplo.</summary>
    public static async Task InitializeAsync(IServiceProvider services, bool seedDemoData)
    {
        using var scope = services.CreateScope();

        var db = scope.ServiceProvider.GetRequiredService<IpicDbContext>();
        await db.Database.EnsureCreatedAsync();

        // Si la base ya existía de una versión anterior, le agrega las columnas nuevas sin borrar nada.
        await EnsureStudentContactColumnsAsync(db);

        if (seedDemoData)
            await scope.ServiceProvider.GetRequiredService<DemoDataSeeder>().SeedAsync();
    }

    private static async Task EnsureStudentContactColumnsAsync(IpicDbContext db)
    {
        var connection = db.Database.GetDbConnection();
        var wasClosed = connection.State != ConnectionState.Open;
        if (wasClosed) await connection.OpenAsync();

        try
        {
            var columns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "PRAGMA table_info('Students')";
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                    columns.Add(reader.GetString(1));
            }

            if (!columns.Contains("TutorPhone"))
                await db.Database.ExecuteSqlRawAsync("ALTER TABLE Students ADD COLUMN TutorPhone TEXT NULL");

            if (!columns.Contains("InstitutionalEmail"))
                await db.Database.ExecuteSqlRawAsync("ALTER TABLE Students ADD COLUMN InstitutionalEmail TEXT NULL");
        }
        finally
        {
            if (wasClosed) await connection.CloseAsync();
        }
    }
}
