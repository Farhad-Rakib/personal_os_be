using Perdios.Application.Common.Exceptions;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.LearningItems.Dtos;
using Perdios.Domain.Entities;
using Perdios.Domain.Enums;

namespace Perdios.Application.LearningItems;

public sealed class LearningItemService : ILearningItemService
{
    private readonly ILearningItemRepository _learningItemRepository;
    private readonly ILearningProgressNoteRepository _progressNoteRepository;
    private readonly IUnitOfWork _unitOfWork;

    public LearningItemService(
        ILearningItemRepository learningItemRepository,
        ILearningProgressNoteRepository progressNoteRepository,
        IUnitOfWork unitOfWork)
    {
        _learningItemRepository = learningItemRepository;
        _progressNoteRepository = progressNoteRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<LearningItemDto>> GetAllAsync(long userId, string? status, string? type, CancellationToken cancellationToken = default)
    {
        var items = await _learningItemRepository.GetAllByUserIdAsync(userId, status, type, cancellationToken);
        return items.Select(ToDto).ToList();
    }

    public async Task<LearningItemDto> GetByIdAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var item = await GetOwnedAsync(userId, id, cancellationToken);
        return ToDto(item);
    }

    public async Task<LearningItemDto> CreateAsync(long userId, CreateLearningItemRequestDto request, CancellationToken cancellationToken = default)
    {
        var item = new LearningItem
        {
            UserId = userId,
            Title = request.Title,
            Type = request.Type,
            SourceUrl = request.SourceUrl,
            TargetCompletionDate = request.TargetCompletionDate,
            Status = request.Status
        };

        await _learningItemRepository.AddAsync(item, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(item);
    }

    public async Task<LearningItemDto> UpdateAsync(long userId, long id, UpdateLearningItemRequestDto request, CancellationToken cancellationToken = default)
    {
        var item = await GetOwnedAsync(userId, id, cancellationToken);

        item.Title = request.Title;
        item.Type = request.Type;
        item.SourceUrl = request.SourceUrl;
        item.TargetCompletionDate = request.TargetCompletionDate;
        item.Status = request.Status;

        _learningItemRepository.Update(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(item);
    }

    public async Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var item = await GetOwnedAsync(userId, id, cancellationToken);

        _learningItemRepository.Delete(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<LearningProgressNoteDto>> GetNotesAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        await GetOwnedAsync(userId, id, cancellationToken);

        var notes = await _progressNoteRepository.GetByLearningItemIdAsync(id, cancellationToken);
        return notes.Select(n => new LearningProgressNoteDto(n.Id, n.Note, n.CreatedAt)).ToList();
    }

    public async Task<LearningProgressNoteDto> AddNoteAsync(long userId, long id, AddProgressNoteRequestDto request, CancellationToken cancellationToken = default)
    {
        await GetOwnedAsync(userId, id, cancellationToken);

        var note = new LearningProgressNote
        {
            LearningItemId = id,
            Note = request.Note
        };

        await _progressNoteRepository.AddAsync(note, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new LearningProgressNoteDto(note.Id, note.Note, note.CreatedAt);
    }

    private async Task<LearningItem> GetOwnedAsync(long userId, long id, CancellationToken cancellationToken)
    {
        return await _learningItemRepository.GetByIdForUserAsync(id, userId, cancellationToken)
            ?? throw new LearningItemNotFoundException();
    }

    private static LearningItemDto ToDto(LearningItem item) => new(
        item.Id,
        item.Title,
        item.Type,
        item.SourceUrl,
        item.TargetCompletionDate,
        item.Status,
        item.TargetCompletionDate.HasValue
            && item.TargetCompletionDate.Value.Date < DateTime.UtcNow.Date
            && item.Status != LearningItemStatus.Completed);
}
