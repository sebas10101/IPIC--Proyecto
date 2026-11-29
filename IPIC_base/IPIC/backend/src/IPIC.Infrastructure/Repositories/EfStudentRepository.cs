using IPIC.Domain.Entities;
using IPIC.Domain.Repositories;
using IPIC.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IPIC.Infrastructure.Repositories;

public sealed class EfStudentRepository(IpicDbContext db, DatabaseHealth health) : IStudentRepository
{
    public async Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken ct)
    {
        health.EnsureAvailable();
        return await db.Students.AsNoTracking().OrderBy(s => s.Matricula).ToListAsync(ct);
    }

    public async Task<Student?> GetByIdAsync(Guid studentId, CancellationToken ct)
    {
        health.EnsureAvailable();
        return await db.Students.AsNoTracking().FirstOrDefaultAsync(s => s.StudentId == studentId, ct);
    }

    public async Task<Student?> GetByMatriculaAsync(string matricula, CancellationToken ct)
    {
        health.EnsureAvailable();
        var value = (matricula ?? string.Empty).Trim();
        return await db.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Matricula == value, ct);
    }

    public async Task AddAsync(Student student, CancellationToken ct)
    {
        health.EnsureAvailable();
        await db.Students.AddAsync(student, ct);
    }
}
