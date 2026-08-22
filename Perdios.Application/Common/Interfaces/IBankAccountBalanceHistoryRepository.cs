using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface IBankAccountBalanceHistoryRepository : IRepository<BankAccountBalanceHistory>
{
    Task<IReadOnlyList<BankAccountBalanceHistory>> GetByBankAccountIdAsync(long bankAccountId, CancellationToken cancellationToken = default);
}
