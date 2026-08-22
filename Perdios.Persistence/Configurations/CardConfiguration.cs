using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Perdios.Domain.Entities;

namespace Perdios.Persistence.Configurations;

public sealed class CardConfiguration : IEntityTypeConfiguration<Card>
{
    public void Configure(EntityTypeBuilder<Card> builder)
    {
        builder.ToTable("cards");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.CardNetwork).HasMaxLength(50).IsRequired();
        builder.Property(x => x.CardType).HasMaxLength(50).IsRequired();
        builder.Property(x => x.CardNumberEncrypted).IsRequired();
        builder.Property(x => x.CardNumberLast4).HasMaxLength(4).IsRequired();
        builder.Property(x => x.PinEncrypted).IsRequired();
        builder.Property(x => x.CvvEncrypted).IsRequired();
        builder.Property(x => x.CardholderName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.CreditLimit).HasColumnType("decimal(18,2)");
        builder.Property(x => x.Notes).HasMaxLength(2000);

        builder.HasIndex(x => x.UserId);
    }
}
