namespace Perdios.Domain.Entities;

public sealed class LearningItem : BaseEntity
{
    public long UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string? SourceUrl { get; set; }
    public DateTime? TargetCompletionDate { get; set; }
    public string Status { get; set; } = string.Empty;

    public ICollection<LearningProgressNote> ProgressNotes { get; set; } = new List<LearningProgressNote>();
}
