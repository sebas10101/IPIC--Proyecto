using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace IPIC.Infrastructure.Persistence.Configurations;

/// <summary>SQLite guarda las fechas como texto sin zona horaria: al leerlas se marcan como UTC.</summary>
internal static class UtcDateTime
{
    public static readonly ValueConverter<DateTime, DateTime> Converter = new(
        v => DateTime.SpecifyKind(v, DateTimeKind.Utc),
        v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
}
