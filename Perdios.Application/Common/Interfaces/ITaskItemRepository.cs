using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface ITaskItemRepository : IRepository<TaskItem>
{
    /// <summary>
    /// <paramref name="from"/>/<paramref name="to"/> filter on DueDate (inclusive) — used for the
    /// calendar month view; tasks with no due date are excluded whenever a range is given.
    /// </summary>
    Task<IReadOnlyList<TaskItem>> GetAllByUserIdAsync(
        long userId, string? status, string? priority, DateTime? from, DateTime? to, CancellationToken cancellationToken = default);

    Task<TaskItem?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default);
}
