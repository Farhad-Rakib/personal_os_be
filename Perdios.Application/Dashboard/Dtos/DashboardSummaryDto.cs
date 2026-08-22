namespace Perdios.Application.Dashboard.Dtos;

public sealed record DashboardSummaryDto(
    decimal NetWorth,
    IReadOnlyList<AttentionItemDto> AttentionItems
);
