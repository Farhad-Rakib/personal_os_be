namespace Perdios.Application.Dashboard;

public interface INetWorthService
{
    Task<decimal> ComputeAsync(long userId, CancellationToken cancellationToken = default);
}
