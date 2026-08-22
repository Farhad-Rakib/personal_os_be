namespace Perdios.Application.Tasks.Dtos;

public sealed record CreateTaskItemRequestDto(
    string Title,
    string? Description,
    DateTime? DueDate,
    string Priority,
    string Status);
