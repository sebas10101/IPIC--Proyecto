namespace IPIC.Domain.Repositories;

public interface IUnidadDeTrabajo
{
    /// <summary>Persiste los cambios pendientes. Lanza DuplicateRecordException si se viola la unicidad.</summary>
    Task SaveChangesAsync(CancellationToken ct);

    /// <summary>Ejecuta la operación dentro de una transacción: confirma si termina bien y revierte si lanza.</summary>
    Task ExecuteInTransactionAsync(Func<CancellationToken, Task> operation, CancellationToken ct);
}
