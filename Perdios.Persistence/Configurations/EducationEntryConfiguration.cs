using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Perdios.Domain.Entities;

namespace Perdios.Persistence.Configurations;

public sealed class EducationEntryConfiguration : IEntityTypeConfiguration<EducationEntry>
{
    public void Configure(EntityTypeBuilder<EducationEntry> builder)
    {
        builder.ToTable("education_entries");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Degree).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Institution).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Location).HasMaxLength(200);
        builder.Property(x => x.StartLabel).IsRequired().HasMaxLength(50);
        builder.Property(x => x.EndLabel).HasMaxLength(50);
        builder.Property(x => x.Description).HasMaxLength(2000);

        builder.HasIndex(x => x.DisplayOrder);
    }
}
