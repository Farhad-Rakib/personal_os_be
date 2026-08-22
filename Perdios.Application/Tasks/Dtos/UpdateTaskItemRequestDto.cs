namespace Perdios.Application.Tasks.Dtos;

public sealed record UpdateTaskItemRequestDto(
    string Title,
    string? Description,
    DateTime? DueDate,
    string Priority,
    string Status);
