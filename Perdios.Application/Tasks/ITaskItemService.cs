using Perdios.Application.Tasks.Dtos;

namespace Perdios.Application.Tasks;

public interface ITaskItemService
{
    Task<IReadOnlyList<TaskItemDto>> GetAllAsync(
        long userId, string? status, string? priority, DateTime? from, DateTime? to, CancellationToken cancellationToken = default);

    Task<TaskItemDto> GetByIdAsync(long userId, long id, CancellationToken cancellationToken = default);
    Task<TaskItemDto> CreateAsync(long userId, CreateTaskItemRequestDto request, CancellationToken cancellationToken = default);
    Task<TaskItemDto> UpdateAsync(long userId, long id, UpdateTaskItemRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default);
}
