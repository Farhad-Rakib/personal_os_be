using Perdios.Application.LearningItems.Dtos;

namespace Perdios.Application.LearningItems;

public interface ILearningItemService
{
    Task<IReadOnlyList<LearningItemDto>> GetAllAsync(long userId, string? status, string? type, CancellationToken cancellationToken = default);
    Task<LearningItemDto> GetByIdAsync(long userId, long id, CancellationToken cancellationToken = default);
    Task<LearningItemDto> CreateAsync(long userId, CreateLearningItemRequestDto request, CancellationToken cancellationToken = default);
    Task<LearningItemDto> UpdateAsync(long userId, long id, UpdateLearningItemRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LearningProgressNoteDto>> GetNotesAsync(long userId, long id, CancellationToken cancellationToken = default);
    Task<LearningProgressNoteDto> AddNoteAsync(long userId, long id, AddProgressNoteRequestDto request, CancellationToken cancellationToken = default);
}
