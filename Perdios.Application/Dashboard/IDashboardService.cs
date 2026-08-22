using Perdios.Application.Dashboard.Dtos;

namespace Perdios.Application.Dashboard;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync(long userId, int lookaheadDays, CancellationToken cancellationToken = default);
}
