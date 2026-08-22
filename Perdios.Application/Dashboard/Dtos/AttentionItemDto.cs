namespace Perdios.Application.Dashboard.Dtos;

public sealed record AttentionItemDto(
    string SourceType,
    long SourceId,
    string Title,
    DateTime DueDate,
    string Category
);
