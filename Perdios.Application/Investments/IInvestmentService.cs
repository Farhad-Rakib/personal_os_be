using Perdios.Application.Investments.Dtos;

namespace Perdios.Application.Investments;

public interface IInvestmentService
{
    Task<IReadOnlyList<InvestmentDto>> GetAllAsync(long userId, string? type, CancellationToken cancellationToken = default);
    Task<InvestmentDto> GetByIdAsync(long userId, long id, CancellationToken cancellationToken = default);
    Task<InvestmentDto> CreateAsync(long userId, CreateInvestmentRequestDto request, CancellationToken cancellationToken = default);
    Task<InvestmentDto> UpdateAsync(long userId, long id, UpdateInvestmentRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default);
    Task<InvestmentDto> UpdateCurrentPriceAsync(long userId, long id, UpdateCurrentPriceRequestDto request, CancellationToken cancellationToken = default);
    Task<PortfolioSummaryDto> GetPortfolioSummaryAsync(long userId, CancellationToken cancellationToken = default);
}
