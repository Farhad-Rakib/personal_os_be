using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Perdios.Domain.Entities;

namespace Perdios.Persistence.Configurations;

public sealed class WorkExperienceConfiguration : IEntityTypeConfiguration<WorkExperience>
{
    public void Configure(EntityTypeBuilder<WorkExperience> builder)
    {
        builder.ToTable("work_experiences");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Role).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Company).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Location).HasMaxLength(200);
        builder.Property(x => x.StartLabel).IsRequired().HasMaxLength(50);
        builder.Property(x => x.EndLabel).HasMaxLength(50);
        builder.Property(x => x.Description).HasMaxLength(2000);
        builder.Property(x => x.TechTags).HasMaxLength(500);

        builder.HasIndex(x => x.DisplayOrder);
    }
}
