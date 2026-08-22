using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

public interface IRecurringTransactionTemplateRepository : IRepository<RecurringTransactionTemplate>
{
    Task<IReadOnlyList<RecurringTransactionTemplate>> GetAllByUserIdAsync(long userId, CancellationToken cancellationToken = default);
    Task<RecurringTransactionTemplate?> GetByIdForUserAsync(long id, long userId, CancellationToken cancellationToken = default);

    /// <summary>Active templates whose NextDueDate has arrived, across every user — used by the scheduled generation job.</summary>
    Task<IReadOnlyList<RecurringTransactionTemplate>> GetDueTemplatesAsync(DateTime asOfUtc, CancellationToken cancellationToken = default);
}
