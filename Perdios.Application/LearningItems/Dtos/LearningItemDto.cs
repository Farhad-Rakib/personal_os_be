namespace Perdios.Application.LearningItems.Dtos;

public sealed record LearningItemDto(
    long Id,
    string Title,
    string Type,
    string? SourceUrl,
    DateTime? TargetCompletionDate,
    string Status,
    bool IsOverdue);
