using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Perdios.Domain.Entities;

namespace Perdios.Persistence.Configurations;

public sealed class RecurringTransactionTemplateConfiguration : IEntityTypeConfiguration<RecurringTransactionTemplate>
{
    public void Configure(EntityTypeBuilder<RecurringTransactionTemplate> builder)
    {
        builder.ToTable("recurring_transaction_templates");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Amount).HasColumnType("decimal(18,2)");
        builder.Property(x => x.Type).HasMaxLength(20).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.Property(x => x.Frequency).HasMaxLength(20).IsRequired();

        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => x.NextDueDate);
        builder.HasIndex(x => x.IsActive);

        builder.HasOne(x => x.FinanceCategory)
            .WithMany()
            .HasForeignKey(x => x.FinanceCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<BankAccount>()
            .WithMany()
            .HasForeignKey(x => x.BankAccountId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
