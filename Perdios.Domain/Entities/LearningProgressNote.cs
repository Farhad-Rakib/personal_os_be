namespace Perdios.Domain.Entities;

public sealed class LearningProgressNote : BaseEntity
{
    public long LearningItemId { get; set; }
    public string Note { get; set; } = string.Empty;

    public LearningItem LearningItem { get; set; } = null!;
}
