namespace Perdios.Application.Tasks.Dtos;

public sealed record TaskItemDto(
    long Id,
    string Title,
    string? Description,
    DateTime? DueDate,
    string Priority,
    string Status,
    bool IsOverdue);
