using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface IBankAccountRepository : IRepository<BankAccount>
{
    Task<IReadOnlyList<BankAccount>> GetAllByUserIdAsync(long userId, CancellationToken cancellationToken = default);
    Task<BankAccount?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default);
}
