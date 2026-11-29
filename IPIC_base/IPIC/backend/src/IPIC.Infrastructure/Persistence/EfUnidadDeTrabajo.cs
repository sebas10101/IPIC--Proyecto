using IPIC.Domain.Exceptions;
using IPIC.Domain.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace IPIC.Infrastructure.Persistence;

public sealed class EfUnidadDeTrabajo(IpicDbContext db, DatabaseHealth health) : IUnidadDeTrabajo
{
    // Códigos extendidos de SQLite para violación de unicidad y de llave primaria.
    private const int SqliteUniqueViolation = 2067;
    private const int SqlitePrimaryKeyViolation = 1555;

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        health.EnsureAvailable();

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException
        {
            SqliteExtendedErrorCode: SqliteUniqueViolation or SqlitePrimaryKeyViolation
        })
        {
            throw new DuplicateRecordException(ex);
        }
    }

    public async Task ExecuteInTransactionAsync(Func<CancellationToken, Task> operation, CancellationToken ct)
    {
        health.EnsureAvailable();

        // Si la operación lanza, la transacción se revierte al liberarse sin Commit.
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        await operation(ct);
        await transaction.CommitAsync(ct);
    }
}
