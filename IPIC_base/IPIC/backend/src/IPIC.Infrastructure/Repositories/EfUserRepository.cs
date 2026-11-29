using IPIC.Domain.Entities;
using IPIC.Domain.Repositories;
using IPIC.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IPIC.Infrastructure.Repositories;

public sealed class EfUserRepository(IpicDbContext db, DatabaseHealth health) : IUserRepository
{
    public async Task<User?> GetByUsernameAsync(string username, CancellationToken ct)
    {
        health.EnsureAvailable();
        var name = (username ?? string.Empty).Trim();
        // La columna Username usa collation NOCASE: no distingue mayúsculas de minúsculas.
        return await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Username == name, ct);
    }

    public async Task<User?> GetByStudentIdAsync(Guid studentId, CancellationToken ct)
    {
        health.EnsureAvailable();
        if (studentId == Guid.Empty) return null;
        return await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.StudentId == studentId, ct);
    }

    public async Task<User?> GetByIdAsync(int id, CancellationToken ct)
    {
        health.EnsureAvailable();
        return await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, ct);
    }

    public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken ct)
    {
        health.EnsureAvailable();
        return await db.Users.AsNoTracking().OrderBy(u => u.Id).ToListAsync(ct);
    }

    public async Task AddAsync(User user, CancellationToken ct)
    {
        health.EnsureAvailable();
        user.Id = 0; // lo asigna la base de datos (autoincremental)
        await db.Users.AddAsync(user, ct);
    }

    public void Update(User user)
    {
        health.EnsureAvailable();
        db.Users.Update(user);
    }
}
