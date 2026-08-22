using Microsoft.EntityFrameworkCore;
using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;
using Perdios.Persistence.Context;

namespace Perdios.Persistence.Repositories;

public sealed class TaskItemRepository : BaseRepository<TaskItem>, ITaskItemRepository
{
    public TaskItemRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<TaskItem>> GetAllByUserIdAsync(
        long userId, string? status, string? priority, DateTime? from, DateTime? to, CancellationToken cancellationToken = default)
    {
        var query = DbContext.TaskItems.AsNoTracking().Where(x => x.UserId == userId);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status);

        if (!string.IsNullOrWhiteSpace(priority))
            query = query.Where(x => x.Priority == priority);

        if (from.HasValue)
            query = query.Where(x => x.DueDate != null && x.DueDate >= from.Value);

        if (to.HasValue)
            query = query.Where(x => x.DueDate != null && x.DueDate <= to.Value);

        return await query.OrderBy(x => x.DueDate).ToListAsync(cancellationToken);
    }

    public async Task<TaskItem?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default)
    {
        return await DbSet.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, cancellationToken);
    }
}
