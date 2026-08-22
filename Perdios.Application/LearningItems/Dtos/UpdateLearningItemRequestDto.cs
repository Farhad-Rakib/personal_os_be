namespace Perdios.Application.LearningItems.Dtos;

public sealed record UpdateLearningItemRequestDto(
    string Title,
    string Type,
    string? SourceUrl,
    DateTime? TargetCompletionDate,
    string Status);
