using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface INotificationRepository : IRepository<Notification>
{
    Task<IReadOnlyList<Notification>> GetAllByUserIdAsync(long userId, CancellationToken cancellationToken = default);
    Task<Notification?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default);
}
