using Perdios.Application.Common.Exceptions;
using Perdios.Application.Tasks;
using Perdios.Application.Tasks.Dtos;
using Perdios.Application.Tests.TestDoubles;
using Perdios.Domain.Enums;

namespace Perdios.Application.Tests;

public class TaskItemServiceTests
{
    private const long UserId = 1;
    private const long OtherUserId = 2;

    private sealed record Harness(TaskItemService Service, FakeTaskItemRepository Repository, FakeUnitOfWork UnitOfWork);

    private static Harness CreateHarness()
    {
        var repository = new FakeTaskItemRepository();
        var unitOfWork = new FakeUnitOfWork();
        return new Harness(new TaskItemService(repository, unitOfWork), repository, unitOfWork);
    }

    private static CreateTaskItemRequestDto ValidCreateRequest(
        string priority = TaskItemPriority.Medium, string status = TaskItemStatus.Todo, DateTime? dueDate = null) =>
        new("Write project proposal", "Draft the initial scope", dueDate, priority, status);

    [Fact]
    public async Task CreateAsync_creates_a_task()
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(UserId, ValidCreateRequest());

        Assert.Equal("Write project proposal", result.Title);
        Assert.Equal(TaskItemStatus.Todo, result.Status);
    }

    [Fact]
    public async Task GetAllAsync_filters_by_status()
    {
        var h = CreateHarness();
        await h.Service.CreateAsync(UserId, ValidCreateRequest(status: TaskItemStatus.Todo));
        await h.Service.CreateAsync(UserId, ValidCreateRequest(status: TaskItemStatus.Done));

        var done = await h.Service.GetAllAsync(UserId, TaskItemStatus.Done, null, null, null);

        var item = Assert.Single(done);
        Assert.Equal(TaskItemStatus.Done, item.Status);
    }

    [Fact]
    public async Task GetAllAsync_filters_by_priority()
    {
        var h = CreateHarness();
        await h.Service.CreateAsync(UserId, ValidCreateRequest(priority: TaskItemPriority.High));
        await h.Service.CreateAsync(UserId, ValidCreateRequest(priority: TaskItemPriority.Low));

        var highPriority = await h.Service.GetAllAsync(UserId, null, TaskItemPriority.High, null, null);

        var item = Assert.Single(highPriority);
        Assert.Equal(TaskItemPriority.High, item.Priority);
    }

    [Fact]
    public async Task GetAllAsync_filters_by_due_date_range_and_excludes_tasks_without_a_due_date()
    {
        var h = CreateHarness();
        var inRange = new DateTime(2026, 3, 15);
        await h.Service.CreateAsync(UserId, ValidCreateRequest(dueDate: inRange));
        await h.Service.CreateAsync(UserId, ValidCreateRequest(dueDate: new DateTime(2026, 4, 1)));
        await h.Service.CreateAsync(UserId, ValidCreateRequest(dueDate: null));

        var marchTasks = await h.Service.GetAllAsync(UserId, null, null, new DateTime(2026, 3, 1), new DateTime(2026, 3, 31));

        var item = Assert.Single(marchTasks);
        Assert.Equal(inRange, item.DueDate);
    }

    [Fact]
    public async Task UpdateAsync_allows_moving_directly_from_Todo_to_Done()
    {
        var h = CreateHarness();
        var item = await h.Service.CreateAsync(UserId, ValidCreateRequest(status: TaskItemStatus.Todo));

        var updated = await h.Service.UpdateAsync(UserId, item.Id, new UpdateTaskItemRequestDto(
            "Write project proposal", "Draft the initial scope", null, TaskItemPriority.Medium, TaskItemStatus.Done));

        Assert.Equal(TaskItemStatus.Done, updated.Status);
    }

    [Fact]
    public async Task IsOverdue_is_true_when_due_date_has_passed_and_not_done()
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(UserId, ValidCreateRequest(
            status: TaskItemStatus.InProgress, dueDate: DateTime.UtcNow.AddDays(-5)));

        Assert.True(result.IsOverdue);
    }

    [Fact]
    public async Task IsOverdue_is_false_when_due_date_has_passed_but_status_is_Done()
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(UserId, ValidCreateRequest(
            status: TaskItemStatus.Done, dueDate: DateTime.UtcNow.AddDays(-5)));

        Assert.False(result.IsOverdue);
    }

    [Fact]
    public async Task IsOverdue_is_false_when_there_is_no_due_date()
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(UserId, ValidCreateRequest(dueDate: null));

        Assert.False(result.IsOverdue);
    }

    [Fact]
    public async Task DeleteAsync_throws_NotFound_for_another_users_task()
    {
        var h = CreateHarness();
        var item = await h.Service.CreateAsync(UserId, ValidCreateRequest());

        await Assert.ThrowsAsync<TaskItemNotFoundException>(() => h.Service.DeleteAsync(OtherUserId, item.Id));
    }

    [Fact]
    public async Task UpdateAsync_throws_NotFound_for_another_users_task()
    {
        var h = CreateHarness();
        var item = await h.Service.CreateAsync(UserId, ValidCreateRequest());

        await Assert.ThrowsAsync<TaskItemNotFoundException>(() => h.Service.UpdateAsync(
            OtherUserId, item.Id, new UpdateTaskItemRequestDto("Hacked", null, null, TaskItemPriority.Low, TaskItemStatus.Done)));
    }
}
