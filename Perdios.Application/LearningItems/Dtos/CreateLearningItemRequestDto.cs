namespace Perdios.Application.LearningItems.Dtos;

public sealed record CreateLearningItemRequestDto(
    string Title,
    string Type,
    string? SourceUrl,
    DateTime? TargetCompletionDate,
    string Status);
