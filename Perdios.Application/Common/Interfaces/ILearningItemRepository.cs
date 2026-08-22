using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface ILearningItemRepository : IRepository<LearningItem>
{
    Task<IReadOnlyList<LearningItem>> GetAllByUserIdAsync(long userId, string? status, string? type, CancellationToken cancellationToken = default);
    Task<LearningItem?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default);
}
