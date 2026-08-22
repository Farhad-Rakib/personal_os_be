using Perdios.Application.Common.Exceptions;
using Perdios.Application.LearningItems;
using Perdios.Application.LearningItems.Dtos;
using Perdios.Application.Tests.TestDoubles;
using Perdios.Domain.Enums;

namespace Perdios.Application.Tests;

public class LearningItemServiceTests
{
    private const long UserId = 1;
    private const long OtherUserId = 2;

    private sealed record Harness(LearningItemService Service, FakeLearningItemRepository Repository, FakeLearningProgressNoteRepository NoteRepository, FakeUnitOfWork UnitOfWork);

    private static Harness CreateHarness()
    {
        var repository = new FakeLearningItemRepository();
        var noteRepository = new FakeLearningProgressNoteRepository();
        var unitOfWork = new FakeUnitOfWork();
        return new Harness(new LearningItemService(repository, noteRepository, unitOfWork), repository, noteRepository, unitOfWork);
    }

    private static CreateLearningItemRequestDto ValidCreateRequest(
        string type = LearningItemType.Course, string status = LearningItemStatus.Planned, DateTime? targetDate = null) =>
        new("Learn Rust", type, "https://rust-lang.org", targetDate, status);

    [Fact]
    public async Task CreateAsync_creates_a_learning_item()
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(UserId, ValidCreateRequest());

        Assert.Equal("Learn Rust", result.Title);
        Assert.Equal(LearningItemStatus.Planned, result.Status);
    }

    [Fact]
    public async Task GetAllAsync_filters_by_status()
    {
        var h = CreateHarness();
        await h.Service.CreateAsync(UserId, ValidCreateRequest(status: LearningItemStatus.Planned));
        await h.Service.CreateAsync(UserId, ValidCreateRequest(status: LearningItemStatus.Completed));

        var completed = await h.Service.GetAllAsync(UserId, LearningItemStatus.Completed, null);

        var item = Assert.Single(completed);
        Assert.Equal(LearningItemStatus.Completed, item.Status);
    }

    [Fact]
    public async Task GetAllAsync_filters_by_type()
    {
        var h = CreateHarness();
        await h.Service.CreateAsync(UserId, ValidCreateRequest(type: LearningItemType.Book));
        await h.Service.CreateAsync(UserId, ValidCreateRequest(type: LearningItemType.Skill));

        var books = await h.Service.GetAllAsync(UserId, null, LearningItemType.Book);

        var item = Assert.Single(books);
        Assert.Equal(LearningItemType.Book, item.Type);
    }

    [Fact]
    public async Task UpdateAsync_allows_moving_directly_from_Planned_to_Completed()
    {
        var h = CreateHarness();
        var item = await h.Service.CreateAsync(UserId, ValidCreateRequest(status: LearningItemStatus.Planned));

        var updated = await h.Service.UpdateAsync(UserId, item.Id, new UpdateLearningItemRequestDto(
            "Learn Rust", LearningItemType.Course, "https://rust-lang.org", null, LearningItemStatus.Completed));

        Assert.Equal(LearningItemStatus.Completed, updated.Status);
    }

    [Fact]
    public async Task IsOverdue_is_true_when_target_date_has_passed_and_not_completed()
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(UserId, ValidCreateRequest(
            status: LearningItemStatus.InProgress, targetDate: DateTime.UtcNow.AddDays(-5)));

        Assert.True(result.IsOverdue);
    }

    [Fact]
    public async Task IsOverdue_is_false_when_target_date_has_passed_but_status_is_Completed()
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(UserId, ValidCreateRequest(
            status: LearningItemStatus.Completed, targetDate: DateTime.UtcNow.AddDays(-5)));

        Assert.False(result.IsOverdue);
    }

    [Fact]
    public async Task IsOverdue_is_false_when_there_is_no_target_date()
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(UserId, ValidCreateRequest(targetDate: null));

        Assert.False(result.IsOverdue);
    }

    [Fact]
    public async Task AddNoteAsync_appends_notes_and_GetNotesAsync_returns_them_oldest_first()
    {
        var h = CreateHarness();
        var item = await h.Service.CreateAsync(UserId, ValidCreateRequest());

        await h.Service.AddNoteAsync(UserId, item.Id, new AddProgressNoteRequestDto("Started chapter 1"));
        await h.Service.AddNoteAsync(UserId, item.Id, new AddProgressNoteRequestDto("Finished chapter 1"));

        var notes = await h.Service.GetNotesAsync(UserId, item.Id);

        Assert.Equal(2, notes.Count);
        Assert.Equal("Started chapter 1", notes[0].Note);
        Assert.Equal("Finished chapter 1", notes[1].Note);
    }

    [Fact]
    public async Task AddNoteAsync_throws_NotFound_for_another_users_item()
    {
        var h = CreateHarness();
        var item = await h.Service.CreateAsync(UserId, ValidCreateRequest());

        await Assert.ThrowsAsync<LearningItemNotFoundException>(
            () => h.Service.AddNoteAsync(OtherUserId, item.Id, new AddProgressNoteRequestDto("Sneaky note")));
    }

    [Fact]
    public async Task DeleteAsync_throws_NotFound_for_another_users_item()
    {
        var h = CreateHarness();
        var item = await h.Service.CreateAsync(UserId, ValidCreateRequest());

        await Assert.ThrowsAsync<LearningItemNotFoundException>(() => h.Service.DeleteAsync(OtherUserId, item.Id));
    }
}
