using Perdios.Application.FinanceTransactions.Dtos;

namespace Perdios.Application.FinanceTransactions;

public interface IFinanceTransactionService
{
    Task<IReadOnlyList<FinanceTransactionDto>> GetAllAsync(
        long userId, DateTime? from, DateTime? to, long? categoryId, string? type, CancellationToken cancellationToken = default);

    Task<FinanceTransactionDto> CreateAsync(long userId, CreateFinanceTransactionRequestDto request, CancellationToken cancellationToken = default);
    Task<FinanceTransactionDto> UpdateAsync(long userId, long id, UpdateFinanceTransactionRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default);
}
