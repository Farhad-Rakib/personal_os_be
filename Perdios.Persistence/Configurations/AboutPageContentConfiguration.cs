using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Perdios.Domain.Entities;

namespace Perdios.Persistence.Configurations;

public sealed class AboutPageContentConfiguration : IEntityTypeConfiguration<AboutPageContent>
{
    public void Configure(EntityTypeBuilder<AboutPageContent> builder)
    {
        builder.ToTable("about_page_content");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Content).IsRequired();
    }
}
