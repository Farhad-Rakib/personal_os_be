using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface IInvestmentRepository : IRepository<Investment>
{
    Task<IReadOnlyList<Investment>> GetAllByUserIdAsync(long userId, string? type, CancellationToken cancellationToken = default);
    Task<Investment?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default);
}
