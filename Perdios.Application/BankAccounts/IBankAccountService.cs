using Perdios.Application.BankAccounts.Dtos;

namespace Perdios.Application.BankAccounts;

public interface IBankAccountService
{
    Task<IReadOnlyList<BankAccountDto>> GetAllAsync(long userId, CancellationToken cancellationToken = default);
    Task<BankAccountDto> GetByIdAsync(long userId, long id, CancellationToken cancellationToken = default);
    Task<BankAccountDto> CreateAsync(long userId, CreateBankAccountRequestDto request, CancellationToken cancellationToken = default);
    Task<BankAccountDto> UpdateAsync(long userId, long id, UpdateBankAccountRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default);
    Task<BankAccountDto> UpdateBalanceAsync(long userId, long id, UpdateBalanceRequestDto request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BalanceHistoryDto>> GetBalanceHistoryAsync(long userId, long id, CancellationToken cancellationToken = default);
    Task<RevealAccountNumberResponseDto> RevealAccountNumberAsync(long userId, long id, CancellationToken cancellationToken = default);
}
