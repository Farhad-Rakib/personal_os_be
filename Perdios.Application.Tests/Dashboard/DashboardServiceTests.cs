using Perdios.Application.Dashboard;
using Perdios.Application.Tests.TestDoubles;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests.Dashboard;

public class DashboardServiceTests
{
    private const long UserId = 1;

    [Fact]
    public async Task GetSummaryAsync_combines_net_worth_and_attention_items()
    {
        var bankAccountRepository = new FakeBankAccountRepository();
        var investmentRepository = new FakeInvestmentRepository();
        var cardRepository = new FakeCardRepository();
        var propertyDocumentRepository = new FakePropertyDocumentRepository();
        var invoiceRepository = new FakeInvoiceRepository();
        var recurringTemplateRepository = new FakeRecurringTransactionTemplateRepository();

        await bankAccountRepository.AddAsync(new BankAccount { UserId = UserId, BankName = "Test Bank", AccountName = "Checking", CurrentBalance = 1500m, Currency = "USD" });
        await propertyDocumentRepository.AddAsync(new PropertyDocument { UserId = UserId, Title = "Passport", Category = "Identity", ExpiryDate = DateTime.UtcNow.AddDays(10) });

        var netWorthService = new NetWorthService(bankAccountRepository, investmentRepository);
        var attentionService = new AttentionService(cardRepository, propertyDocumentRepository, investmentRepository, invoiceRepository, recurringTemplateRepository);
        var service = new DashboardService(attentionService, netWorthService);

        var summary = await service.GetSummaryAsync(UserId, 60);

        Assert.Equal(1500m, summary.NetWorth);
        var item = Assert.Single(summary.AttentionItems);
        Assert.Equal(AttentionSourceType.PropertyDocument, item.SourceType);
    }
}
