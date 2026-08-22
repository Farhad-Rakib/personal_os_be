using Perdios.Application.Common.Exceptions;
using Perdios.Application.Investments;
using Perdios.Application.Investments.Dtos;
using Perdios.Application.Tests.TestDoubles;
using Perdios.Domain.Enums;

namespace Perdios.Application.Tests;

public class InvestmentServiceTests
{
    private const long UserId = 1;
    private const long OtherUserId = 2;

    private sealed record Harness(InvestmentService Service, FakeInvestmentRepository Repository, FakeUnitOfWork UnitOfWork);

    private static Harness CreateHarness()
    {
        var repository = new FakeInvestmentRepository();
        var unitOfWork = new FakeUnitOfWork();
        return new Harness(new InvestmentService(repository, unitOfWork), repository, unitOfWork);
    }

    private static CreateInvestmentRequestDto FixedDepositRequest(DateTime? purchaseDate = null, DateTime? maturityDate = null) => new(
        InvestmentType.FixedDeposit, "First National Bank", "FD-001", 100_000m, 10m, null,
        purchaseDate ?? DateTime.UtcNow, maturityDate ?? DateTime.UtcNow.AddYears(1), null, null, null);

    private static CreateInvestmentRequestDto SecurityRequest(decimal quantity = 100m, decimal currentUnitPrice = 25m) => new(
        InvestmentType.Security, "Brokerage Co", null, null, null, null, DateTime.UtcNow, null, quantity, currentUnitPrice, null);

    [Fact]
    public async Task CreateAsync_computes_CurrentValue_on_the_returned_dto()
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(UserId, FixedDepositRequest(purchaseDate: DateTime.UtcNow, maturityDate: DateTime.UtcNow.AddYears(1)));

        Assert.Equal(100_000m, result.CurrentValue);
    }

    [Fact]
    public async Task CreateAsync_computes_CurrentValue_for_a_Security_as_quantity_times_price()
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(UserId, SecurityRequest(quantity: 40m, currentUnitPrice: 15m));

        Assert.Equal(600m, result.CurrentValue);
    }

    [Fact]
    public async Task GetAllAsync_filters_by_type()
    {
        var h = CreateHarness();
        await h.Service.CreateAsync(UserId, FixedDepositRequest());
        await h.Service.CreateAsync(UserId, SecurityRequest());

        var securities = await h.Service.GetAllAsync(UserId, InvestmentType.Security);

        var investment = Assert.Single(securities);
        Assert.Equal(InvestmentType.Security, investment.Type);
    }

    [Fact]
    public async Task GetAllAsync_only_returns_the_requesting_users_investments()
    {
        var h = CreateHarness();
        await h.Service.CreateAsync(UserId, FixedDepositRequest());
        await h.Service.CreateAsync(OtherUserId, FixedDepositRequest());

        var investments = await h.Service.GetAllAsync(UserId, null);

        Assert.Single(investments);
    }

    [Fact]
    public async Task UpdateCurrentPriceAsync_updates_the_price_for_a_Security()
    {
        var h = CreateHarness();
        var security = await h.Service.CreateAsync(UserId, SecurityRequest(quantity: 10m, currentUnitPrice: 20m));

        var updated = await h.Service.UpdateCurrentPriceAsync(UserId, security.Id, new UpdateCurrentPriceRequestDto(30m));

        Assert.Equal(30m, updated.CurrentUnitPrice);
        Assert.Equal(300m, updated.CurrentValue);
    }

    [Fact]
    public async Task UpdateCurrentPriceAsync_throws_for_a_non_Security_investment()
    {
        var h = CreateHarness();
        var fd = await h.Service.CreateAsync(UserId, FixedDepositRequest());

        await Assert.ThrowsAsync<InvalidInvestmentOperationException>(
            () => h.Service.UpdateCurrentPriceAsync(UserId, fd.Id, new UpdateCurrentPriceRequestDto(30m)));
    }

    [Fact]
    public async Task DeleteAsync_throws_NotFound_for_another_users_investment()
    {
        var h = CreateHarness();
        var investment = await h.Service.CreateAsync(UserId, FixedDepositRequest());

        await Assert.ThrowsAsync<InvestmentNotFoundException>(() => h.Service.DeleteAsync(OtherUserId, investment.Id));
    }

    [Fact]
    public async Task GetPortfolioSummaryAsync_totals_match_a_manual_sum_grouped_by_type()
    {
        var h = CreateHarness();
        var purchase = DateTime.UtcNow;
        await h.Service.CreateAsync(UserId, FixedDepositRequest(purchaseDate: purchase, maturityDate: purchase.AddYears(1)));
        await h.Service.CreateAsync(UserId, SecurityRequest(quantity: 10m, currentUnitPrice: 50m));

        var summary = await h.Service.GetPortfolioSummaryAsync(UserId);

        var fdSummary = summary.ByType.Single(t => t.Type == InvestmentType.FixedDeposit);
        var securitySummary = summary.ByType.Single(t => t.Type == InvestmentType.Security);

        Assert.Equal(100_000m, fdSummary.Invested);
        Assert.Equal(500m, securitySummary.CurrentValue);
        Assert.Equal(fdSummary.CurrentValue + securitySummary.CurrentValue, summary.TotalCurrentValue);
        Assert.Equal(fdSummary.Invested + securitySummary.Invested, summary.TotalInvested);
    }
}
