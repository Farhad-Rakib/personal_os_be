using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Perdios.Application.Common.Configuration;
using Perdios.Application.Common.Interfaces;

namespace Perdios.Infrastructure.Scheduling;

/// <summary>
/// The product's one shared background-job runner. On each tick it
/// resolves a fresh scope and invokes every registered
/// <see cref="IScheduledJob"/> in sequence. No persistence, no retry, no
/// dashboard — a deliberately lightweight background service, not a job
/// scheduler package (see decisions.md, task-group-05).
/// </summary>
public sealed class PeriodicHostedService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<PeriodicHostedService> _logger;
    private readonly SchedulingOptions _options;

    public PeriodicHostedService(IServiceProvider serviceProvider, ILogger<PeriodicHostedService> logger, IOptions<SchedulingOptions> options)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _options = options.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(_options.TickIntervalMinutes));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await RunJobsAsync(stoppingToken);
        }
    }

    private async Task RunJobsAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var jobs = scope.ServiceProvider.GetServices<IScheduledJob>();

        foreach (var job in jobs)
        {
            try
            {
                await job.RunAsync(scope.ServiceProvider, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Scheduled job {JobType} failed.", job.GetType().Name);
            }
        }
    }
}
