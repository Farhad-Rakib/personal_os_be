using Perdios.Application.Dashboard.Dtos;

namespace Perdios.Application.Dashboard;

public interface IAttentionService
{
    Task<IReadOnlyList<AttentionItemDto>> GetAttentionItemsAsync(long userId, int lookaheadDays, CancellationToken cancellationToken = default);
}
