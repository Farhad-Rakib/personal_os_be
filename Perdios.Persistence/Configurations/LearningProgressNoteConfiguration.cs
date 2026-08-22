using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Perdios.Domain.Entities;

namespace Perdios.Persistence.Configurations;

public sealed class LearningProgressNoteConfiguration : IEntityTypeConfiguration<LearningProgressNote>
{
    public void Configure(EntityTypeBuilder<LearningProgressNote> builder)
    {
        builder.ToTable("learning_progress_notes");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Note).HasMaxLength(4000).IsRequired();

        builder.HasIndex(x => x.LearningItemId);
    }
}
