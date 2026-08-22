using Perdios.Application.Dashboard.Dtos;

namespace Perdios.Application.Dashboard;

public sealed class DashboardService : IDashboardService
{
    private readonly IAttentionService _attentionService;
    private readonly INetWorthService _netWorthService;

    public DashboardService(IAttentionService attentionService, INetWorthService netWorthService)
    {
        _attentionService = attentionService;
        _netWorthService = netWorthService;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync(long userId, int lookaheadDays, CancellationToken cancellationToken = default)
    {
        var netWorth = await _netWorthService.ComputeAsync(userId, cancellationToken);
        var attentionItems = await _attentionService.GetAttentionItemsAsync(userId, lookaheadDays, cancellationToken);

        return new DashboardSummaryDto(netWorth, attentionItems);
    }
}
