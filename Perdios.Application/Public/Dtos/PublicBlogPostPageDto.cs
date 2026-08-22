namespace Perdios.Application.Public.Dtos;

public sealed record PublicBlogPostPageDto(
    IReadOnlyList<PublicBlogPostSummaryDto> Items,
    int Page,
    int PageSize,
    int TotalCount);
