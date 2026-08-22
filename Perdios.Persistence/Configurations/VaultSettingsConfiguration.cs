using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Perdios.Domain.Entities;

namespace Perdios.Persistence.Configurations;

public sealed class VaultSettingsConfiguration : IEntityTypeConfiguration<VaultSettings>
{
    public void Configure(EntityTypeBuilder<VaultSettings> builder)
    {
        builder.ToTable("vault_settings");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Salt).IsRequired();
        builder.Property(x => x.Iterations).IsRequired();
        builder.Property(x => x.CanaryCiphertext).IsRequired();

        builder.HasIndex(x => x.UserId).IsUnique();
    }
}
