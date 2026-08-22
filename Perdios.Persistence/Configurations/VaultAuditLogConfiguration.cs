using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Perdios.Domain.Entities;

namespace Perdios.Persistence.Configurations;

public sealed class VaultAuditLogConfiguration : IEntityTypeConfiguration<VaultAuditLog>
{
    public void Configure(EntityTypeBuilder<VaultAuditLog> builder)
    {
        builder.ToTable("vault_audit_logs");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Action).HasMaxLength(50).IsRequired();
        builder.Property(x => x.EntityType).HasMaxLength(100);

        builder.HasIndex(x => x.UserId);
    }
}
