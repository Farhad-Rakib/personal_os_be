using Microsoft.Extensions.DependencyInjection;
using Perdios.Application.Common;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.Notifications;

namespace Perdios.Application.Dashboard;

/// <summary>
/// For every user, runs the same attention query the Dashboard uses and,
/// for each item not already logged in AttentionCheckLog for its exact
/// (source, due date) key, creates a notification and pushes it live.
/// TryLogAsync's unique-index-backed insert is what actually prevents a
/// duplicate notification across ticks — this loop just skips whatever
/// it reports as already logged.
/// </summary>
public sealed class AttentionNotificationJob : IScheduledJob
{
    public async Task RunAsync(IServiceProvider scope, CancellationToken cancellationToken = default)
    {
        var userRepository = scope.GetRequiredService<IUserRepository>();
        var attentionService = scope.GetRequiredService<IAttentionService>();
        var checkLogRepository = scope.GetRequiredService<IAttentionCheckLogRepository>();
        var notificationService = scope.GetRequiredService<INotificationService>();

        var users = await userRepository.GetAllAsync(cancellationToken);

        foreach (var user in users)
        {
            var items = await attentionService.GetAttentionItemsAsync(user.Id, AttentionWindow.LookaheadDays, cancellationToken);

            foreach (var item in items)
            {
                var isNewlyLogged = await checkLogRepository.TryLogAsync(user.Id, item.SourceType, item.SourceId, item.DueDate, cancellationToken);
                if (!isNewlyLogged)
                    continue;

                await notificationService.CreateNotificationAsync(
                    user.Id,
                    item.Category,
                    item.Title,
                    item.SourceType,
                    item.SourceId,
                    LinkPathFor(item.SourceType),
                    cancellationToken);
            }
        }
    }

    private static string LinkPathFor(string sourceType) => sourceType switch
    {
        AttentionSourceType.Card => "/cards",
        AttentionSourceType.PropertyDocument => "/documents",
        AttentionSourceType.Investment => "/investments",
        AttentionSourceType.Invoice => "/freelance/invoices",
        AttentionSourceType.RecurringTransactionTemplate => "/finance/recurring",
        _ => "/dashboard"
    };
}
