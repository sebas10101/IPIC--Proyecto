using IPIC.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IPIC.Infrastructure.Persistence.Configurations;

public sealed class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
{
    public void Configure(EntityTypeBuilder<Attendance> b)
    {
        b.ToTable("Attendances");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.Property(x => x.Type).HasConversion<string>().HasMaxLength(10).IsRequired();
        b.Property(x => x.Source).HasConversion<string>().HasMaxLength(10).IsRequired();
        b.Property(x => x.ScanDateTime).HasConversion(UtcDateTime.Converter).IsRequired();
        b.Property(x => x.Note).HasMaxLength(255);
        b.Property(x => x.RegisteredBy).HasMaxLength(60);

        b.HasOne<Student>().WithMany().HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.StudentId, x.ScanDateTime });
        b.HasIndex(x => x.ScanDateTime);
    }
}
