using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Perdios.Domain.Entities;

namespace Perdios.Persistence.Configurations;

public sealed class BankAccountBalanceHistoryConfiguration : IEntityTypeConfiguration<BankAccountBalanceHistory>
{
    public void Configure(EntityTypeBuilder<BankAccountBalanceHistory> builder)
    {
        builder.ToTable("bank_account_balance_history");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.PreviousBalance).HasColumnType("decimal(18,2)");
        builder.Property(x => x.NewBalance).HasColumnType("decimal(18,2)");
        builder.Property(x => x.Note).HasMaxLength(500);

        builder.HasIndex(x => x.BankAccountId);
    }
}
