using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Perdios.Domain.Entities;

namespace Perdios.Persistence.Configurations;

public sealed class FinanceTransactionConfiguration : IEntityTypeConfiguration<FinanceTransaction>
{
    public void Configure(EntityTypeBuilder<FinanceTransaction> builder)
    {
        builder.ToTable("finance_transactions");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Amount).HasColumnType("decimal(18,2)");
        builder.Property(x => x.Type).HasMaxLength(20).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(500);

        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => x.Date);
        builder.HasIndex(x => x.FinanceCategoryId);

        builder.HasOne(x => x.FinanceCategory)
            .WithMany()
            .HasForeignKey(x => x.FinanceCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<BankAccount>()
            .WithMany()
            .HasForeignKey(x => x.BankAccountId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<RecurringTransactionTemplate>()
            .WithMany()
            .HasForeignKey(x => x.RecurringTemplateId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
