namespace IPIC.Domain.Exceptions;

/// <summary>No hay conexión con la base de datos institucional. Cualquier repositorio puede lanzarla.</summary>
public sealed class DataSourceUnavailableException()
    : Exception("No fue posible conectar con la base de datos institucional.");
