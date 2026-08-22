using Perdios.Application.Common.Exceptions;
using Perdios.Application.Notifications;
using Perdios.Application.Tests.TestDoubles;

namespace Perdios.Application.Tests.Notifications;

public class NotificationServiceTests
{
    private const long UserId = 1;
    private const long OtherUserId = 2;

    private sealed record Harness(NotificationService Service, FakeNotificationRepository Repository, FakeNotificationPusher Pusher, FakeUnitOfWork UnitOfWork);

    private static Harness CreateHarness()
    {
        var repository = new FakeNotificationRepository();
        var pusher = new FakeNotificationPusher();
        var unitOfWork = new FakeUnitOfWork();
        var service = new NotificationService(repository, pusher, unitOfWork);
        return new Harness(service, repository, pusher, unitOfWork);
    }

    [Fact]
    public async Task CreateNotificationAsync_persists_and_pushes_the_notification()
    {
        var h = CreateHarness();

        var dto = await h.Service.CreateNotificationAsync(UserId, "BillsDue", "Rent is due", "RecurringTransactionTemplate", 7, "/finance/recurring");

        Assert.Equal("BillsDue", dto.Type);
        Assert.Equal("Rent is due", dto.Message);
        Assert.False(dto.IsRead);
        Assert.Equal("RecurringTransactionTemplate", dto.SourceType);
        Assert.Equal(7, dto.SourceId);
        Assert.Equal("/finance/recurring", dto.LinkPath);

        var pushed = Assert.Single(h.Pusher.Pushed);
        Assert.Equal(UserId, pushed.UserId);
        Assert.Equal(dto.Id, pushed.Notification.Id);
    }

    [Fact]
    public async Task CreateNotificationAsync_allows_omitting_source_fields()
    {
        var h = CreateHarness();

        var dto = await h.Service.CreateNotificationAsync(UserId, "Info", "Just an FYI");

        Assert.Null(dto.SourceType);
        Assert.Null(dto.SourceId);
        Assert.Null(dto.LinkPath);
    }

    [Fact]
    public async Task GetNotificationsAsync_only_returns_the_requesting_users_notifications()
    {
        var h = CreateHarness();
        await h.Service.CreateNotificationAsync(UserId, "Info", "Mine");
        await h.Service.CreateNotificationAsync(OtherUserId, "Info", "Not mine");

        var notifications = await h.Service.GetNotificationsAsync(UserId);

        var notification = Assert.Single(notifications);
        Assert.Equal("Mine", notification.Message);
    }

    [Fact]
    public async Task MarkAsReadAsync_marks_the_owning_users_notification_as_read()
    {
        var h = CreateHarness();
        var dto = await h.Service.CreateNotificationAsync(UserId, "Info", "Mine");

        await h.Service.MarkAsReadAsync(UserId, dto.Id);

        var notifications = await h.Service.GetNotificationsAsync(UserId);
        Assert.True(Assert.Single(notifications).IsRead);
    }

    [Fact]
    public async Task MarkAsReadAsync_throws_when_the_notification_belongs_to_another_user()
    {
        var h = CreateHarness();
        var dto = await h.Service.CreateNotificationAsync(OtherUserId, "Info", "Not mine");

        await Assert.ThrowsAsync<NotificationNotFoundException>(() => h.Service.MarkAsReadAsync(UserId, dto.Id));
    }

    [Fact]
    public async Task DeleteNotificationAsync_removes_the_owning_users_notification()
    {
        var h = CreateHarness();
        var dto = await h.Service.CreateNotificationAsync(UserId, "Info", "Mine");

        await h.Service.DeleteNotificationAsync(UserId, dto.Id);

        Assert.Empty(await h.Service.GetNotificationsAsync(UserId));
    }

    [Fact]
    public async Task DeleteNotificationAsync_throws_when_the_notification_belongs_to_another_user()
    {
        var h = CreateHarness();
        var dto = await h.Service.CreateNotificationAsync(OtherUserId, "Info", "Not mine");

        await Assert.ThrowsAsync<NotificationNotFoundException>(() => h.Service.DeleteNotificationAsync(UserId, dto.Id));
    }
}
