namespace Perdios.Application.Investments.Dtos;

public sealed record TypeSummaryDto(string Type, decimal Invested, decimal CurrentValue);

public sealed record PortfolioSummaryDto(decimal TotalInvested, decimal TotalCurrentValue, IReadOnlyList<TypeSummaryDto> ByType);
