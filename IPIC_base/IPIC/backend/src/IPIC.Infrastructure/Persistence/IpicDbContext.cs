using IPIC.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IPIC.Infrastructure.Persistence;

public sealed class IpicDbContext(DbContextOptions<IpicDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Attendance> Attendances => Set<Attendance>();
    public DbSet<IncidentResolution> IncidentResolutions => Set<IncidentResolution>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.ApplyConfigurationsFromAssembly(typeof(IpicDbContext).Assembly);
    }
}
