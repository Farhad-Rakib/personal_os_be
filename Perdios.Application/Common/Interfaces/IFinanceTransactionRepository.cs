using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface IFinanceTransactionRepository : IRepository<FinanceTransaction>
{
    Task<IReadOnlyList<FinanceTransaction>> GetAllByUserIdAsync(
        long userId, DateTime? from, DateTime? to, long? categoryId, string? type, CancellationToken cancellationToken = default);

    Task<FinanceTransaction?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default);
}
