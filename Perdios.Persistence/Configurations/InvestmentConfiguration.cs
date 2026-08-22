using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Perdios.Domain.Entities;

namespace Perdios.Persistence.Configurations;

public sealed class InvestmentConfiguration : IEntityTypeConfiguration<Investment>
{
    public void Configure(EntityTypeBuilder<Investment> builder)
    {
        builder.ToTable("investments");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Type).HasMaxLength(30).IsRequired();
        builder.Property(x => x.InstitutionName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.AccountOrCertificateNumber).HasMaxLength(100);
        builder.Property(x => x.PrincipalAmount).HasColumnType("decimal(18,2)");
        builder.Property(x => x.InterestRate).HasColumnType("decimal(9,4)");
        builder.Property(x => x.MaturityValue).HasColumnType("decimal(18,2)");
        builder.Property(x => x.Quantity).HasColumnType("decimal(18,4)");
        builder.Property(x => x.CurrentUnitPrice).HasColumnType("decimal(18,4)");
        builder.Property(x => x.Notes).HasMaxLength(2000);

        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => x.Type);
    }
}
