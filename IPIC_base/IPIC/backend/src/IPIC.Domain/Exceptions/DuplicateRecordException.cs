namespace IPIC.Domain.Exceptions;

/// <summary>Se intentó guardar un registro que viola una restricción de unicidad.</summary>
public sealed class DuplicateRecordException(Exception innerException)
    : Exception("Ya existe un registro con esos datos.", innerException);
