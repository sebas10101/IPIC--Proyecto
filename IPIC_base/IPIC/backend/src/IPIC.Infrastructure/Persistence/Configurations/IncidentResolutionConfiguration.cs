using IPIC.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IPIC.Infrastructure.Persistence.Configurations;

public sealed class IncidentResolutionConfiguration : IEntityTypeConfiguration<IncidentResolution>
{
    public void Configure(EntityTypeBuilder<IncidentResolution> b)
    {
        b.ToTable("IncidentResolutions");
        b.HasKey(x => x.Key);
        b.Property(x => x.Key).HasColumnName("IncidentKey").HasMaxLength(200);
        b.Property(x => x.ResolvedBy).HasMaxLength(60).IsRequired();
        b.Property(x => x.ResolvedAtUtc).HasConversion(UtcDateTime.Converter);
        b.Property(x => x.Note).HasMaxLength(255);
    }
}
