using Perdios.Application.Investments;
using Perdios.Domain.Entities;
using Perdios.Domain.Enums;

namespace Perdios.Application.Tests;

public class InvestmentValueCalculatorTests
{
    private static Investment FixedDeposit(decimal principal, decimal ratePercent, DateTime purchaseDate, DateTime? maturityDate, decimal? maturityValue = null) => new()
    {
        Type = InvestmentType.FixedDeposit,
        PrincipalAmount = principal,
        InterestRate = ratePercent,
        PurchaseDate = purchaseDate,
        MaturityDate = maturityDate,
        MaturityValue = maturityValue
    };

    [Fact]
    public void Calculate_for_a_Security_multiplies_quantity_by_current_unit_price()
    {
        var investment = new Investment { Type = InvestmentType.Security, Quantity = 50m, CurrentUnitPrice = 12.5m };

        var value = InvestmentValueCalculator.Calculate(investment, DateTime.UtcNow);

        Assert.Equal(625m, value);
    }

    [Fact]
    public void Calculate_on_the_purchase_date_returns_the_principal_with_no_accrued_interest()
    {
        var purchase = new DateTime(2026, 1, 1);
        var investment = FixedDeposit(100_000m, 10m, purchase, purchase.AddYears(1));

        var value = InvestmentValueCalculator.Calculate(investment, purchase);

        Assert.Equal(100_000m, value);
    }

    [Fact]
    public void Calculate_at_full_term_without_a_MaturityValue_override_equals_principal_plus_full_terms_interest()
    {
        var purchase = new DateTime(2026, 1, 1);
        var maturity = purchase.AddDays(365);
        var investment = FixedDeposit(100_000m, 10m, purchase, maturity);

        var value = InvestmentValueCalculator.Calculate(investment, maturity);

        // 100,000 + 100,000 * 0.10 * (365/365) = 110,000
        Assert.Equal(110_000m, value);
    }

    [Fact]
    public void Calculate_long_past_maturity_without_an_override_is_capped_at_the_full_term_value()
    {
        var purchase = new DateTime(2026, 1, 1);
        var maturity = purchase.AddDays(365);
        var investment = FixedDeposit(100_000m, 10m, purchase, maturity);

        var value = InvestmentValueCalculator.Calculate(investment, maturity.AddYears(4));

        Assert.Equal(110_000m, value);
    }

    [Fact]
    public void Calculate_once_matured_with_a_MaturityValue_override_returns_the_override_not_the_estimate()
    {
        var purchase = new DateTime(2026, 1, 1);
        var maturity = purchase.AddDays(365);
        var investment = FixedDeposit(100_000m, 10m, purchase, maturity, maturityValue: 112_500m);

        var value = InvestmentValueCalculator.Calculate(investment, maturity);

        Assert.Equal(112_500m, value);
    }

    [Fact]
    public void Calculate_before_maturity_uses_the_estimate_even_when_a_MaturityValue_override_is_set()
    {
        var purchase = new DateTime(2026, 1, 1);
        var maturity = purchase.AddDays(365);
        var investment = FixedDeposit(100_000m, 10m, purchase, maturity, maturityValue: 112_500m);

        var value = InvestmentValueCalculator.Calculate(investment, purchase.AddDays(182));

        // The estimate at day 182, NOT the maturity-value override — the
        // override only applies once MaturityDate has actually passed.
        Assert.NotEqual(112_500m, value);
        Assert.True(value > 100_000m && value < 110_000m);
    }

    [Fact]
    public void Calculate_partway_through_the_term_matches_a_hand_computed_simple_interest_estimate()
    {
        var purchase = new DateTime(2026, 1, 1);
        var maturity = purchase.AddDays(365);
        var investment = FixedDeposit(200_000m, 8m, purchase, maturity);
        var asOf = purchase.AddDays(100);

        var value = InvestmentValueCalculator.Calculate(investment, asOf);

        var expected = 200_000m + 200_000m * (8m / 100m) * (decimal)(100.0 / 365.0);
        Assert.Equal(expected, value);
    }
}
