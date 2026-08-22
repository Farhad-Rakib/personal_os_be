using Microsoft.Extensions.DependencyInjection;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.Dashboard;
using Perdios.Application.Notifications;
using Perdios.Application.Tests.TestDoubles;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests.Dashboard;

public class AttentionNotificationJobTests
{
    private sealed record Harness(
        AttentionNotificationJob Job,
        IServiceProvider Scope,
        FakeUserRepository UserRepository,
        FakeCardRepository CardRepository,
        FakeAttentionCheckLogRepository CheckLogRepository,
        FakeNotificationRepository NotificationRepository,
        FakeNotificationPusher NotificationPusher);

    private static Harness CreateHarness()
    {
        var userRepository = new FakeUserRepository();
        var cardRepository = new FakeCardRepository();
        var propertyDocumentRepository = new FakePropertyDocumentRepository();
        var investmentRepository = new FakeInvestmentRepository();
        var invoiceRepository = new FakeInvoiceRepository();
        var recurringTemplateRepository = new FakeRecurringTransactionTemplateRepository();
        var checkLogRepository = new FakeAttentionCheckLogRepository();
        var notificationRepository = new FakeNotificationRepository();
        var notificationPusher = new FakeNotificationPusher();
        var unitOfWork = new FakeUnitOfWork();

        var services = new ServiceCollection();
        services.AddSingleton<IUserRepository>(userRepository);
        services.AddSingleton<IAttentionService>(new AttentionService(cardRepository, propertyDocumentRepository, investmentRepository, invoiceRepository, recurringTemplateRepository));
        services.AddSingleton<IAttentionCheckLogRepository>(checkLogRepository);
        services.AddSingleton<INotificationService>(new NotificationService(notificationRepository, notificationPusher, unitOfWork));
        var provider = services.BuildServiceProvider();

        return new Harness(new AttentionNotificationJob(), provider, userRepository, cardRepository, checkLogRepository, notificationRepository, notificationPusher);
    }

    [Fact]
    public async Task RunAsync_produces_exactly_one_notification_for_a_due_item_across_multiple_ticks()
    {
        var h = CreateHarness();
        var user = await h.UserRepository.AddAsync(new User("Test User", "test@example.com", "hash"));
        var soon = DateTime.UtcNow.AddDays(10);
        await h.CardRepository.AddAsync(new Card
        {
            UserId = user.Id,
            CardNetwork = "Visa",
            CardType = "Credit",
            CardNumberLast4 = "4242",
            CardholderName = "Test User",
            ExpiryMonth = soon.Month,
            ExpiryYear = soon.Year
        });

        await h.Job.RunAsync(h.Scope);
        await h.Job.RunAsync(h.Scope);
        await h.Job.RunAsync(h.Scope);

        var notifications = await h.NotificationRepository.GetAllByUserIdAsync(user.Id);
        Assert.Single(notifications);
        Assert.Single(h.NotificationPusher.Pushed);
    }

    [Fact]
    public async Task RunAsync_sets_SourceType_SourceId_and_LinkPath_on_the_created_notification()
    {
        var h = CreateHarness();
        var user = await h.UserRepository.AddAsync(new User("Test User", "test@example.com", "hash"));
        var soon = DateTime.UtcNow.AddDays(10);
        var card = await h.CardRepository.AddAsync(new Card
        {
            UserId = user.Id,
            CardNetwork = "Visa",
            CardType = "Credit",
            CardNumberLast4 = "4242",
            CardholderName = "Test User",
            ExpiryMonth = soon.Month,
            ExpiryYear = soon.Year
        });

        await h.Job.RunAsync(h.Scope);

        var notification = Assert.Single(await h.NotificationRepository.GetAllByUserIdAsync(user.Id));
        Assert.Equal(AttentionSourceType.Card, notification.SourceType);
        Assert.Equal(card.Id, notification.SourceId);
        Assert.Equal("/cards", notification.LinkPath);
    }

    [Fact]
    public async Task RunAsync_does_not_notify_a_user_with_nothing_due()
    {
        var h = CreateHarness();
        var user = await h.UserRepository.AddAsync(new User("Test User", "test@example.com", "hash"));

        await h.Job.RunAsync(h.Scope);

        Assert.Empty(await h.NotificationRepository.GetAllByUserIdAsync(user.Id));
    }
}
