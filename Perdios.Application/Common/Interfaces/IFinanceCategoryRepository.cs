using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface IFinanceCategoryRepository : IRepository<FinanceCategory>
{
    Task<IReadOnlyList<FinanceCategory>> GetAllByUserIdAsync(long userId, CancellationToken cancellationToken = default);
    Task<FinanceCategory?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default);
    Task<bool> IsInUseAsync(long categoryId, CancellationToken cancellationToken = default);
}
