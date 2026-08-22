using Perdios.Domain.Entities;
using Perdios.Domain.Enums;

namespace Perdios.Application.Investments;

/// <summary>
/// Pure, stateless CurrentValue estimation — a stated approximation, not a
/// bank-accurate calculation (see decisions.md, task-group-06). Takes
/// <paramref name="asOfUtc"/> explicitly rather than reading
/// <c>DateTime.UtcNow</c> internally so callers (and tests) can pin the
/// "today" the estimate is computed against.
/// </summary>
public static class InvestmentValueCalculator
{
    public static decimal Calculate(Investment investment, DateTime asOfUtc)
    {
        if (investment.Type == InvestmentType.Security)
        {
            return (investment.Quantity ?? 0) * (investment.CurrentUnitPrice ?? 0);
        }

        var today = asOfUtc.Date;
        var purchaseDate = investment.PurchaseDate.Date;
        var isMatured = investment.MaturityDate.HasValue && today >= investment.MaturityDate.Value.Date;

        if (investment.MaturityValue.HasValue && isMatured)
        {
            return investment.MaturityValue.Value;
        }

        var principal = investment.PrincipalAmount ?? 0;
        var ratePercent = investment.InterestRate ?? 0;

        var elapsedDays = Math.Max((today - purchaseDate).TotalDays, 0);
        if (investment.MaturityDate.HasValue)
        {
            var totalTermDays = Math.Max((investment.MaturityDate.Value.Date - purchaseDate).TotalDays, 0);
            elapsedDays = Math.Min(elapsedDays, totalTermDays);
        }

        return principal + principal * (ratePercent / 100m) * (decimal)(elapsedDays / 365.0);
    }
}
