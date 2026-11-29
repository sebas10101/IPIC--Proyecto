using IPIC.Domain.Entities;

namespace IPIC.Domain.Repositories;

public interface IStudentRepository
{
    /// <summary>Todos los alumnos ordenados por matrícula.</summary>
    Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken ct);

    Task<Student?> GetByIdAsync(Guid studentId, CancellationToken ct);

    Task<Student?> GetByMatriculaAsync(string matricula, CancellationToken ct);

    /// <summary>Agrega el alumno. Se persiste con IUnidadDeTrabajo.</summary>
    Task AddAsync(Student student, CancellationToken ct);
}
