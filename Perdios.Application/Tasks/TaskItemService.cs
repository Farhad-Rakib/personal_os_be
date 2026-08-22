using Perdios.Application.Common.Exceptions;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.Tasks.Dtos;
using Perdios.Domain.Entities;
using Perdios.Domain.Enums;

namespace Perdios.Application.Tasks;

public sealed class TaskItemService : ITaskItemService
{
    private readonly ITaskItemRepository _taskItemRepository;
    private readonly IUnitOfWork _unitOfWork;

    public TaskItemService(ITaskItemRepository taskItemRepository, IUnitOfWork unitOfWork)
    {
        _taskItemRepository = taskItemRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<TaskItemDto>> GetAllAsync(
        long userId, string? status, string? priority, DateTime? from, DateTime? to, CancellationToken cancellationToken = default)
    {
        var items = await _taskItemRepository.GetAllByUserIdAsync(userId, status, priority, AsUtc(from), AsUtc(to), cancellationToken);
        return items.Select(ToDto).ToList();
    }

    public async Task<TaskItemDto> GetByIdAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var item = await GetOwnedAsync(userId, id, cancellationToken);
        return ToDto(item);
    }

    public async Task<TaskItemDto> CreateAsync(long userId, CreateTaskItemRequestDto request, CancellationToken cancellationToken = default)
    {
        var item = new TaskItem
        {
            UserId = userId,
            Title = request.Title,
            Description = request.Description,
            DueDate = AsUtc(request.DueDate),
            Priority = request.Priority,
            Status = request.Status
        };

        await _taskItemRepository.AddAsync(item, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(item);
    }

    public async Task<TaskItemDto> UpdateAsync(long userId, long id, UpdateTaskItemRequestDto request, CancellationToken cancellationToken = default)
    {
        var item = await GetOwnedAsync(userId, id, cancellationToken);

        item.Title = request.Title;
        item.Description = request.Description;
        item.DueDate = AsUtc(request.DueDate);
        item.Priority = request.Priority;
        item.Status = request.Status;

        _taskItemRepository.Update(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(item);
    }

    public async Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var item = await GetOwnedAsync(userId, id, cancellationToken);

        _taskItemRepository.Delete(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<TaskItem> GetOwnedAsync(long userId, long id, CancellationToken cancellationToken)
    {
        return await _taskItemRepository.GetByIdForUserAsync(id, userId, cancellationToken)
            ?? throw new TaskItemNotFoundException();
    }

    /// <summary>
    /// Npgsql rejects DateTime.Kind=Unspecified against "timestamp with time zone" columns —
    /// and System.Text.Json deserializes a date-only "2026-08-22" JSON value with Kind=Unspecified,
    /// not Utc. The date itself is already what the caller meant; only the Kind tag needs fixing.
    /// </summary>
    private static DateTime? AsUtc(DateTime? value) =>
        value.HasValue ? DateTime.SpecifyKind(value.Value, DateTimeKind.Utc) : null;

    private static TaskItemDto ToDto(TaskItem item) => new(
        item.Id,
        item.Title,
        item.Description,
        item.DueDate,
        item.Priority,
        item.Status,
        item.DueDate.HasValue
            && item.DueDate.Value.Date < DateTime.UtcNow.Date
            && item.Status != TaskItemStatus.Done);
}
