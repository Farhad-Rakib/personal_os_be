using Perdios.Application.FinanceCategories.Dtos;

namespace Perdios.Application.FinanceCategories;

public interface IFinanceCategoryService
{
    Task<IReadOnlyList<FinanceCategoryDto>> GetAllAsync(long userId, CancellationToken cancellationToken = default);
    Task<FinanceCategoryDto> CreateAsync(long userId, CreateFinanceCategoryRequestDto request, CancellationToken cancellationToken = default);
    Task<FinanceCategoryDto> UpdateAsync(long userId, long id, UpdateFinanceCategoryRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default);
}
