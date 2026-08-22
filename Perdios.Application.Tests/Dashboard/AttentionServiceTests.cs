using Perdios.Application.Dashboard;
using Perdios.Application.Tests.TestDoubles;
using Perdios.Domain.Entities;
using Perdios.Domain.Enums;

namespace Perdios.Application.Tests.Dashboard;

public class AttentionServiceTests
{
    private const long UserId = 1;
    private const int LookaheadDays = 60;

    private sealed record Harness(
        AttentionService Service,
        FakeCardRepository CardRepository,
        FakePropertyDocumentRepository PropertyDocumentRepository,
        FakeInvestmentRepository InvestmentRepository,
        FakeInvoiceRepository InvoiceRepository,
        FakeRecurringTransactionTemplateRepository RecurringTemplateRepository);

    private static Harness CreateHarness()
    {
        var cardRepository = new FakeCardRepository();
        var propertyDocumentRepository = new FakePropertyDocumentRepository();
        var investmentRepository = new FakeInvestmentRepository();
        var invoiceRepository = new FakeInvoiceRepository();
        var recurringTemplateRepository = new FakeRecurringTransactionTemplateRepository();

        var service = new AttentionService(cardRepository, propertyDocumentRepository, investmentRepository, invoiceRepository, recurringTemplateRepository);

        return new Harness(service, cardRepository, propertyDocumentRepository, investmentRepository, invoiceRepository, recurringTemplateRepository);
    }

    [Fact]
    public async Task GetAttentionItemsAsync_includes_card_expiring_within_window()
    {
        var h = CreateHarness();
        var soon = DateTime.UtcNow.AddDays(10);
        await h.CardRepository.AddAsync(new Card
        {
            UserId = UserId,
            CardNetwork = "Visa",
            CardType = "Credit",
            CardNumberLast4 = "4242",
            CardholderName = "Test User",
            ExpiryMonth = soon.Month,
            ExpiryYear = soon.Year
        });

        var items = await h.Service.GetAttentionItemsAsync(UserId, LookaheadDays);

        var item = Assert.Single(items);
        Assert.Equal(AttentionSourceType.Card, item.SourceType);
        Assert.Equal(AttentionCategory.CardsExpiring, item.Category);
    }

    [Fact]
    public async Task GetAttentionItemsAsync_excludes_card_expiring_outside_window()
    {
        var h = CreateHarness();
        var farOut = DateTime.UtcNow.AddDays(200);
        await h.CardRepository.AddAsync(new Card
        {
            UserId = UserId,
            CardNetwork = "Visa",
            CardType = "Credit",
            CardNumberLast4 = "4242",
            CardholderName = "Test User",
            ExpiryMonth = farOut.Month,
            ExpiryYear = farOut.Year
        });

        var items = await h.Service.GetAttentionItemsAsync(UserId, LookaheadDays);

        Assert.Empty(items);
    }

    [Fact]
    public async Task GetAttentionItemsAsync_includes_property_document_expiring_within_window()
    {
        var h = CreateHarness();
        await h.PropertyDocumentRepository.AddAsync(new PropertyDocument
        {
            UserId = UserId,
            Title = "Passport",
            Category = "Identity",
            ExpiryDate = DateTime.UtcNow.AddDays(30)
        });

        var items = await h.Service.GetAttentionItemsAsync(UserId, LookaheadDays);

        var item = Assert.Single(items);
        Assert.Equal(AttentionSourceType.PropertyDocument, item.SourceType);
        Assert.Equal(AttentionCategory.DocumentsExpiring, item.Category);
    }

    [Fact]
    public async Task GetAttentionItemsAsync_includes_investment_maturing_within_window()
    {
        var h = CreateHarness();
        await h.InvestmentRepository.AddAsync(new Investment
        {
            UserId = UserId,
            Type = InvestmentType.FixedDeposit,
            InstitutionName = "Test Bank",
            PurchaseDate = DateTime.UtcNow.AddYears(-1),
            MaturityDate = DateTime.UtcNow.AddDays(20)
        });

        var items = await h.Service.GetAttentionItemsAsync(UserId, LookaheadDays);

        var item = Assert.Single(items);
        Assert.Equal(AttentionSourceType.Investment, item.SourceType);
        Assert.Equal(AttentionCategory.InvestmentsMaturing, item.Category);
    }

    [Fact]
    public async Task GetAttentionItemsAsync_includes_overdue_invoice_regardless_of_window()
    {
        var h = CreateHarness();
        var client = new Client { UserId = UserId, Name = "Acme" };
        await h.InvoiceRepository.AddAsync(new Invoice
        {
            UserId = UserId,
            Client = client,
            InvoiceNumber = "INV-0001",
            IssueDate = DateTime.UtcNow.AddDays(-30),
            DueDate = DateTime.UtcNow.AddDays(-5),
            Status = InvoiceStatus.Sent,
            Total = 500m
        });

        var items = await h.Service.GetAttentionItemsAsync(UserId, LookaheadDays);

        var item = Assert.Single(items);
        Assert.Equal(AttentionSourceType.Invoice, item.SourceType);
        Assert.Equal(AttentionCategory.InvoicesOverdue, item.Category);
    }

    [Fact]
    public async Task GetAttentionItemsAsync_excludes_paid_overdue_invoice()
    {
        var h = CreateHarness();
        var client = new Client { UserId = UserId, Name = "Acme" };
        await h.InvoiceRepository.AddAsync(new Invoice
        {
            UserId = UserId,
            Client = client,
            InvoiceNumber = "INV-0001",
            IssueDate = DateTime.UtcNow.AddDays(-30),
            DueDate = DateTime.UtcNow.AddDays(-5),
            Status = InvoiceStatus.Paid,
            Total = 500m
        });

        var items = await h.Service.GetAttentionItemsAsync(UserId, LookaheadDays);

        Assert.Empty(items);
    }

    [Fact]
    public async Task GetAttentionItemsAsync_includes_active_recurring_template_due_within_window()
    {
        var h = CreateHarness();
        await h.RecurringTemplateRepository.AddAsync(new RecurringTransactionTemplate
        {
            UserId = UserId,
            Amount = 100m,
            Type = TransactionType.Expense,
            Frequency = RecurringFrequency.Monthly,
            NextDueDate = DateTime.UtcNow.AddDays(5),
            IsActive = true,
            Description = "Rent"
        });

        var items = await h.Service.GetAttentionItemsAsync(UserId, LookaheadDays);

        var item = Assert.Single(items);
        Assert.Equal(AttentionSourceType.RecurringTransactionTemplate, item.SourceType);
        Assert.Equal(AttentionCategory.BillsDue, item.Category);
    }

    [Fact]
    public async Task GetAttentionItemsAsync_excludes_inactive_recurring_template()
    {
        var h = CreateHarness();
        await h.RecurringTemplateRepository.AddAsync(new RecurringTransactionTemplate
        {
            UserId = UserId,
            Amount = 100m,
            Type = TransactionType.Expense,
            Frequency = RecurringFrequency.Monthly,
            NextDueDate = DateTime.UtcNow.AddDays(5),
            IsActive = false,
            Description = "Rent"
        });

        var items = await h.Service.GetAttentionItemsAsync(UserId, LookaheadDays);

        Assert.Empty(items);
    }

    [Fact]
    public async Task GetAttentionItemsAsync_only_returns_items_for_the_requesting_user()
    {
        var h = CreateHarness();
        await h.PropertyDocumentRepository.AddAsync(new PropertyDocument
        {
            UserId = 999,
            Title = "Someone else's document",
            Category = "Identity",
            ExpiryDate = DateTime.UtcNow.AddDays(10)
        });

        var items = await h.Service.GetAttentionItemsAsync(UserId, LookaheadDays);

        Assert.Empty(items);
    }
}
