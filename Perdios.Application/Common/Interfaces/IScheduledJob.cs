namespace Perdios.Application.Common.Interfaces;

/// <summary>
/// A unit of work run periodically by <c>Perdios.Infrastructure.Scheduling.PeriodicHostedService</c>.
/// Implementations should take no constructor dependencies of their own
/// (they're registered once, e.g. as a singleton) — every tick hands in a
/// fresh, tick-scoped <see cref="IServiceProvider"/> to resolve scoped
/// services (repositories, <see cref="IUnitOfWork"/>) from, since the host
/// itself is long-lived but each tick needs its own DbContext lifetime.
/// </summary>
public interface IScheduledJob
{
    Task RunAsync(IServiceProvider scope, CancellationToken cancellationToken = default);
}
