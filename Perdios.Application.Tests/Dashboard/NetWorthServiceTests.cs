using Perdios.Application.Dashboard;
using Perdios.Application.Tests.TestDoubles;
using Perdios.Domain.Entities;
using Perdios.Domain.Enums;

namespace Perdios.Application.Tests.Dashboard;

public class NetWorthServiceTests
{
    private const long UserId = 1;

    private sealed record Harness(NetWorthService Service, FakeBankAccountRepository BankAccountRepository, FakeInvestmentRepository InvestmentRepository);

    private static Harness CreateHarness()
    {
        var bankAccountRepository = new FakeBankAccountRepository();
        var investmentRepository = new FakeInvestmentRepository();
        var service = new NetWorthService(bankAccountRepository, investmentRepository);
        return new Harness(service, bankAccountRepository, investmentRepository);
    }

    [Fact]
    public async Task ComputeAsync_sums_bank_balances_and_security_investment_current_values()
    {
        var h = CreateHarness();
        await h.BankAccountRepository.AddAsync(new BankAccount { UserId = UserId, BankName = "Test Bank", AccountName = "Checking", CurrentBalance = 1000m, Currency = "USD" });
        await h.BankAccountRepository.AddAsync(new BankAccount { UserId = UserId, BankName = "Test Bank", AccountName = "Savings", CurrentBalance = 2500m, Currency = "USD" });
        await h.InvestmentRepository.AddAsync(new Investment
        {
            UserId = UserId,
            Type = InvestmentType.Security,
            InstitutionName = "Broker",
            PurchaseDate = DateTime.UtcNow.AddYears(-1),
            Quantity = 10m,
            CurrentUnitPrice = 50m
        });

        var netWorth = await h.Service.ComputeAsync(UserId);

        // 1000 + 2500 bank + (10 * 50) security value
        Assert.Equal(4000m, netWorth);
    }

    [Fact]
    public async Task ComputeAsync_ignores_other_users_accounts_and_investments()
    {
        var h = CreateHarness();
        await h.BankAccountRepository.AddAsync(new BankAccount { UserId = 999, BankName = "Test Bank", AccountName = "Checking", CurrentBalance = 5000m, Currency = "USD" });

        var netWorth = await h.Service.ComputeAsync(UserId);

        Assert.Equal(0m, netWorth);
    }
}
