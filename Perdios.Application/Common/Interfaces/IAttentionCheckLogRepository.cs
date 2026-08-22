namespace Perdios.Application.Common.Interfaces;

public interface IAttentionCheckLogRepository : IRepository<Domain.Entities.AttentionCheckLog>
{
    /// <summary>
    /// Attempts to log (userId, sourceType, sourceId, dueDate) as notified
    /// and commits just that insert immediately. Returns true if this call
    /// is the one that created the row (safe to notify), false if a row
    /// for this key already existed — whether found by a cheap pre-check
    /// or by catching the unique index's constraint violation on insert.
    /// That constraint, not the pre-check, is the actual atomic dedup
    /// guarantee (see AttentionCheckLogConfiguration); callers must treat
    /// false as "already notified, skip" rather than an error.
    /// </summary>
    Task<bool> TryLogAsync(long userId, string sourceType, long sourceId, DateTime dueDate, CancellationToken cancellationToken = default);
}
