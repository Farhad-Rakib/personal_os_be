using Perdios.Application.Common.Exceptions;
using Perdios.Application.Invoices;
using Perdios.Application.Invoices.Dtos;
using Perdios.Application.Tests.TestDoubles;
using Perdios.Domain.Entities;
using Perdios.Domain.Enums;

namespace Perdios.Application.Tests;

public class InvoiceServiceTests
{
    private const long UserId = 1;
    private const long OtherUserId = 2;

    private sealed record Harness(
        InvoiceService Service,
        FakeInvoiceRepository InvoiceRepository,
        FakeInvoiceLineItemRepository LineItemRepository,
        FakeClientRepository ClientRepository,
        FakeProjectRepository ProjectRepository,
        FakeFinanceCategoryRepository FinanceCategoryRepository,
        FakeFinanceTransactionRepository FinanceTransactionRepository,
        FakeInvoicePdfGenerator PdfGenerator,
        FakeUnitOfWork UnitOfWork);

    private static Harness CreateHarness()
    {
        var invoiceRepository = new FakeInvoiceRepository();
        var lineItemRepository = new FakeInvoiceLineItemRepository();
        var clientRepository = new FakeClientRepository();
        var projectRepository = new FakeProjectRepository();
        var financeCategoryRepository = new FakeFinanceCategoryRepository();
        var financeTransactionRepository = new FakeFinanceTransactionRepository();
        var pdfGenerator = new FakeInvoicePdfGenerator();
        var unitOfWork = new FakeUnitOfWork();

        var service = new InvoiceService(
            invoiceRepository, lineItemRepository, clientRepository, projectRepository,
            financeCategoryRepository, financeTransactionRepository, pdfGenerator, unitOfWork);

        return new Harness(service, invoiceRepository, lineItemRepository, clientRepository, projectRepository, financeCategoryRepository, financeTransactionRepository, pdfGenerator, unitOfWork);
    }

    private static async Task<long> CreateClientId(Harness h, long userId = UserId)
    {
        var client = await h.ClientRepository.AddAsync(new Client { UserId = userId, Name = "Acme Corp", Email = "billing@acme.test" });
        return client.Id;
    }

    private static CreateInvoiceRequestDto ValidCreateRequest(long clientId, string? invoiceNumber = null, DateTime? issueDate = null, DateTime? dueDate = null, string status = InvoiceStatus.Draft) => new(
        clientId, null, invoiceNumber,
        issueDate ?? DateTime.UtcNow.Date,
        dueDate ?? DateTime.UtcNow.Date.AddDays(14),
        status,
        [new CreateInvoiceLineItemRequestDto("Design work", 10m, 100m), new CreateInvoiceLineItemRequestDto("Hosting", 1m, 50m)]);

    [Fact]
    public async Task CreateAsync_computes_Subtotal_and_Total_from_line_items()
    {
        var h = CreateHarness();
        var clientId = await CreateClientId(h);

        var result = await h.Service.CreateAsync(UserId, ValidCreateRequest(clientId));

        Assert.Equal(1050m, result.Subtotal); // 10*100 + 1*50
        Assert.Equal(1050m, result.Total);
        Assert.Equal(2, result.LineItems.Count);
    }

    [Fact]
    public async Task CreateAsync_auto_generates_a_sequential_invoice_number_when_none_is_provided()
    {
        var h = CreateHarness();
        var clientId = await CreateClientId(h);

        var first = await h.Service.CreateAsync(UserId, ValidCreateRequest(clientId));
        var second = await h.Service.CreateAsync(UserId, ValidCreateRequest(clientId));

        Assert.Equal("INV-0001", first.InvoiceNumber);
        Assert.Equal("INV-0002", second.InvoiceNumber);
    }

    [Fact]
    public async Task CreateAsync_respects_a_manually_provided_invoice_number()
    {
        var h = CreateHarness();
        var clientId = await CreateClientId(h);

        var result = await h.Service.CreateAsync(UserId, ValidCreateRequest(clientId, invoiceNumber: "CUSTOM-007"));

        Assert.Equal("CUSTOM-007", result.InvoiceNumber);
    }

    [Fact]
    public async Task CreateAsync_throws_when_the_invoice_number_is_already_taken_for_this_user()
    {
        var h = CreateHarness();
        var clientId = await CreateClientId(h);
        await h.Service.CreateAsync(UserId, ValidCreateRequest(clientId, invoiceNumber: "INV-0001"));

        await Assert.ThrowsAsync<DuplicateInvoiceNumberException>(
            () => h.Service.CreateAsync(UserId, ValidCreateRequest(clientId, invoiceNumber: "INV-0001")));
    }

    [Fact]
    public async Task CreateAsync_throws_when_the_client_belongs_to_another_user()
    {
        var h = CreateHarness();
        var clientId = await CreateClientId(h, userId: OtherUserId);

        await Assert.ThrowsAsync<ClientNotFoundException>(() => h.Service.CreateAsync(UserId, ValidCreateRequest(clientId)));
    }

    [Fact]
    public async Task IsOverdue_is_true_when_past_due_and_not_paid()
    {
        var h = CreateHarness();
        var clientId = await CreateClientId(h);

        var result = await h.Service.CreateAsync(UserId, ValidCreateRequest(
            clientId, issueDate: DateTime.UtcNow.Date.AddDays(-30), dueDate: DateTime.UtcNow.Date.AddDays(-10), status: InvoiceStatus.Sent));

        Assert.True(result.IsOverdue);
    }

    [Fact]
    public async Task IsOverdue_is_false_when_past_due_but_marked_paid()
    {
        var h = CreateHarness();
        var clientId = await CreateClientId(h);

        var result = await h.Service.CreateAsync(UserId, ValidCreateRequest(
            clientId, issueDate: DateTime.UtcNow.Date.AddDays(-30), dueDate: DateTime.UtcNow.Date.AddDays(-10), status: InvoiceStatus.Paid));

        Assert.False(result.IsOverdue);
    }

    [Fact]
    public async Task MarkPaidAsync_without_the_link_option_creates_no_FinanceTransaction()
    {
        var h = CreateHarness();
        var clientId = await CreateClientId(h);
        var invoice = await h.Service.CreateAsync(UserId, ValidCreateRequest(clientId));

        var result = await h.Service.MarkPaidAsync(UserId, invoice.Id, new MarkPaidRequestDto(false));

        Assert.Equal(InvoiceStatus.Paid, result.Status);
        Assert.Null(result.LinkedFinanceTransactionId);
        Assert.Empty(await h.FinanceTransactionRepository.GetAllByUserIdAsync(UserId, null, null, null, null));
    }

    [Fact]
    public async Task MarkPaidAsync_with_the_link_option_creates_exactly_one_income_transaction_for_the_invoice_total()
    {
        var h = CreateHarness();
        var clientId = await CreateClientId(h);
        var invoice = await h.Service.CreateAsync(UserId, ValidCreateRequest(clientId));

        var result = await h.Service.MarkPaidAsync(UserId, invoice.Id, new MarkPaidRequestDto(true));

        var transactions = await h.FinanceTransactionRepository.GetAllByUserIdAsync(UserId, null, null, null, null);
        var transaction = Assert.Single(transactions);
        Assert.Equal(TransactionType.Income, transaction.Type);
        Assert.Equal(invoice.Total, transaction.Amount);
        Assert.Equal(result.LinkedFinanceTransactionId, transaction.Id);
    }

    [Fact]
    public async Task MarkPaidAsync_called_twice_with_the_link_option_creates_only_one_transaction()
    {
        var h = CreateHarness();
        var clientId = await CreateClientId(h);
        var invoice = await h.Service.CreateAsync(UserId, ValidCreateRequest(clientId));

        await h.Service.MarkPaidAsync(UserId, invoice.Id, new MarkPaidRequestDto(true));
        await h.Service.MarkPaidAsync(UserId, invoice.Id, new MarkPaidRequestDto(true));

        var transactions = await h.FinanceTransactionRepository.GetAllByUserIdAsync(UserId, null, null, null, null);
        Assert.Single(transactions);
    }

    [Fact]
    public async Task MarkPaidAsync_reuses_the_same_Freelance_Income_category_across_invoices()
    {
        var h = CreateHarness();
        var clientId = await CreateClientId(h);
        var invoiceA = await h.Service.CreateAsync(UserId, ValidCreateRequest(clientId, invoiceNumber: "INV-A"));
        var invoiceB = await h.Service.CreateAsync(UserId, ValidCreateRequest(clientId, invoiceNumber: "INV-B"));

        await h.Service.MarkPaidAsync(UserId, invoiceA.Id, new MarkPaidRequestDto(true));
        await h.Service.MarkPaidAsync(UserId, invoiceB.Id, new MarkPaidRequestDto(true));

        var categories = await h.FinanceCategoryRepository.GetAllByUserIdAsync(UserId);
        Assert.Single(categories, c => c.Name == "Freelance Income");
    }

    [Fact]
    public async Task DeleteAsync_does_not_remove_the_linked_FinanceTransaction()
    {
        var h = CreateHarness();
        var clientId = await CreateClientId(h);
        var invoice = await h.Service.CreateAsync(UserId, ValidCreateRequest(clientId));
        await h.Service.MarkPaidAsync(UserId, invoice.Id, new MarkPaidRequestDto(true));

        await h.Service.DeleteAsync(UserId, invoice.Id);

        var transactions = await h.FinanceTransactionRepository.GetAllByUserIdAsync(UserId, null, null, null, null);
        Assert.Single(transactions);
    }

    [Fact]
    public async Task UpdateAsync_replaces_line_items_and_recomputes_totals()
    {
        var h = CreateHarness();
        var clientId = await CreateClientId(h);
        var invoice = await h.Service.CreateAsync(UserId, ValidCreateRequest(clientId));

        var updated = await h.Service.UpdateAsync(UserId, invoice.Id, new UpdateInvoiceRequestDto(
            clientId, null, invoice.InvoiceNumber, invoice.IssueDate, invoice.DueDate, InvoiceStatus.Sent,
            [new CreateInvoiceLineItemRequestDto("New scope", 2m, 200m)]));

        Assert.Equal(400m, updated.Total);
        var lineItem = Assert.Single(updated.LineItems);
        Assert.Equal("New scope", lineItem.Description);
    }

    [Fact]
    public async Task GeneratePdfAsync_passes_the_owned_invoice_to_the_generator()
    {
        var h = CreateHarness();
        var clientId = await CreateClientId(h);
        var invoice = await h.Service.CreateAsync(UserId, ValidCreateRequest(clientId));

        var bytes = await h.Service.GeneratePdfAsync(UserId, invoice.Id);

        Assert.NotEmpty(bytes);
        Assert.Equal(invoice.Id, h.PdfGenerator.LastInvoice?.Id);
    }
}
