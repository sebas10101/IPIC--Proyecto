using IPIC.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IPIC.Infrastructure.Persistence.Configurations;

public sealed class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> b)
    {
        b.ToTable("Students", t => t.HasCheckConstraint("CK_Students_Semester", "Semester BETWEEN 1 AND 6"));
        b.HasKey(x => x.StudentId);
        b.Property(x => x.StudentId).ValueGeneratedNever();
        b.Property(x => x.Matricula).HasMaxLength(20).IsRequired();
        b.Property(x => x.FullName).HasMaxLength(120).IsRequired();
        b.Property(x => x.Specialty).HasMaxLength(60).IsRequired();
        b.Property(x => x.Semester).IsRequired();
        b.Property(x => x.Group).HasColumnName("GroupName").HasMaxLength(10).IsRequired();
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(15).IsRequired();
        b.Property(x => x.TutorPhone).HasMaxLength(20);
        b.Property(x => x.InstitutionalEmail).HasMaxLength(120);
        b.HasIndex(x => x.Matricula).IsUnique();
    }
}
