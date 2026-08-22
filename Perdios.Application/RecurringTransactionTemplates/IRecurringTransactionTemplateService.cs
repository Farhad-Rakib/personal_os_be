using Perdios.Application.RecurringTransactionTemplates.Dtos;

namespace Perdios.Application.RecurringTransactionTemplates;

public interface IRecurringTransactionTemplateService
{
    Task<IReadOnlyList<RecurringTransactionTemplateDto>> GetAllAsync(long userId, CancellationToken cancellationToken = default);
    Task<RecurringTransactionTemplateDto> CreateAsync(long userId, CreateRecurringTransactionTemplateRequestDto request, CancellationToken cancellationToken = default);
    Task<RecurringTransactionTemplateDto> UpdateAsync(long userId, long id, UpdateRecurringTransactionTemplateRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default);
}
