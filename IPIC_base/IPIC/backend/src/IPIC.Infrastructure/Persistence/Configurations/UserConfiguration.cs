using IPIC.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IPIC.Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> b)
    {
        b.ToTable("Users");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedOnAdd();

        // Sin llave foránea: el personal que no es alumno guarda Guid.Empty en este campo.
        b.Property(x => x.StudentId);
        b.HasIndex(x => x.StudentId);

        b.Property(x => x.FullName).HasMaxLength(120).IsRequired();
        // NOCASE: "Maria_Admin" y "maria_admin" son el mismo usuario (igual que antes en memoria).
        b.Property(x => x.Username).HasMaxLength(50).UseCollation("NOCASE").IsRequired();
        b.Property(x => x.PasswordHash).HasMaxLength(255).IsRequired();
        b.Property(x => x.Role).HasMaxLength(30).IsRequired();
        b.Property(x => x.IsActive).IsRequired();
        b.Property(x => x.CreatedAtUtc).HasConversion(UtcDateTime.Converter);
        b.HasIndex(x => x.Username).IsUnique();
    }
}
