using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface ICardRepository : IRepository<Card>
{
    Task<IReadOnlyList<Card>> GetAllByUserIdAsync(long userId, CancellationToken cancellationToken = default);
    Task<Card?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default);
}
