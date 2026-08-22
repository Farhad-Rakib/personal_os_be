namespace Perdios.Domain.Entities;

/// <summary>
/// One row per (user, source item, due date) that the attention job has
/// already notified on. A unique index on those four columns is what
/// actually prevents a duplicate notification across ticks — see
/// AttentionNotificationJob, which relies on catching the resulting
/// constraint violation rather than trusting a check-then-insert.
/// </summary>
public sealed class AttentionCheckLog : BaseEntity
{
    public long UserId { get; set; }
    public string SourceType { get; set; } = string.Empty;
    public long SourceId { get; set; }
    public DateTime DueDate { get; set; }
}
