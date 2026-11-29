using IPIC.Domain.Entities;

namespace IPIC.Domain.Repositories;

public interface IUserRepository
{
    /// <summary>Búsqueda sin distinguir mayúsculas; null si no existe.</summary>
    Task<User?> GetByUsernameAsync(string username, CancellationToken ct);

    /// <summary>Cuenta ligada al alumno; null si no existe o si studentId es Guid.Empty.</summary>
    Task<User?> GetByStudentIdAsync(Guid studentId, CancellationToken ct);

    Task<User?> GetByIdAsync(int id, CancellationToken ct);

    /// <summary>Todos los usuarios ordenados por Id.</summary>
    Task<IReadOnlyList<User>> GetAllAsync(CancellationToken ct);

    /// <summary>Agrega el usuario. El Id se asigna al guardar con IUnidadDeTrabajo.</summary>
    Task AddAsync(User user, CancellationToken ct);

    /// <summary>Marca el usuario como modificado. Se persiste con IUnidadDeTrabajo.</summary>
    void Update(User user);
}
