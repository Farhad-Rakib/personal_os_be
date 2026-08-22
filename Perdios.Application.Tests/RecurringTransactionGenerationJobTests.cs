using Microsoft.Extensions.DependencyInjection;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.RecurringTransactionTemplates;
using Perdios.Application.Tests.TestDoubles;
using Perdios.Domain.Entities;
using Perdios.Domain.Enums;

namespace Perdios.Application.Tests;

public class RecurringTransactionGenerationJobTests
{
    private const long UserId = 1;

    private sealed record Harness(
        RecurringTransactionGenerationJob Job,
        IServiceProvider Scope,
        FakeRecurringTransactionTemplateRepository TemplateRepository,
        FakeFinanceTransactionRepository TransactionRepository,
        FakeUnitOfWork UnitOfWork);

    private static Harness CreateHarness()
    {
        var templateRepository = new FakeRecurringTransactionTemplateRepository();
        var transactionRepository = new FakeFinanceTransactionRepository();
        var unitOfWork = new FakeUnitOfWork();

        var services = new ServiceCollection();
        services.AddSingleton<IRecurringTransactionTemplateRepository>(templateRepository);
        services.AddSingleton<IFinanceTransactionRepository>(transactionRepository);
        services.AddSingleton<IUnitOfWork>(unitOfWork);
        var provider = services.BuildServiceProvider();

        return new Harness(new RecurringTransactionGenerationJob(), provider, templateRepository, transactionRepository, unitOfWork);
    }

    [Fact]
    public async Task RunAsync_generates_a_transaction_for_a_due_template()
    {
        var h = CreateHarness();
        var template = await h.TemplateRepository.AddAsync(new RecurringTransactionTemplate
        {
            UserId = UserId,
            FinanceCategoryId = 5,
            Amount = 1200m,
            Type = TransactionType.Expense,
            Description = "Rent",
            Frequency = RecurringFrequency.Monthly,
            NextDueDate = new DateTime(2026, 3, 1),
            IsActive = true
        });

        await h.Job.RunAsync(h.Scope);

        var transactions = await h.TransactionRepository.GetAllByUserIdAsync(UserId, null, null, null, null);
        var transaction = Assert.Single(transactions);
        Assert.Equal(1200m, transaction.Amount);
        Assert.Equal(template.Id, transaction.RecurringTemplateId);
    }

    [Theory]
    [InlineData(RecurringFrequency.Weekly, "2026-03-08")]
    [InlineData(RecurringFrequency.Monthly, "2026-04-01")]
    [InlineData(RecurringFrequency.Yearly, "2027-03-01")]
    public async Task RunAsync_advances_NextDueDate_by_the_templates_frequency(string frequency, string expectedNextDueDate)
    {
        var h = CreateHarness();
        var template = await h.TemplateRepository.AddAsync(new RecurringTransactionTemplate
        {
            UserId = UserId,
            FinanceCategoryId = 5,
            Amount = 100m,
            Type = TransactionType.Expense,
            Frequency = frequency,
            NextDueDate = new DateTime(2026, 3, 1),
            IsActive = true
        });

        await h.Job.RunAsync(h.Scope);

        var refreshed = await h.TemplateRepository.GetByIdForUserAsync(template.Id, UserId);
        Assert.Equal(DateTime.Parse(expectedNextDueDate), refreshed!.NextDueDate);
    }

    [Fact]
    public async Task RunAsync_never_generates_two_transactions_from_the_same_template_across_two_ticks_on_the_same_day()
    {
        var h = CreateHarness();
        // Due "today" (not some fixed past date) so that advancing by one
        // Frequency period unambiguously lands in the future relative to
        // the real wall-clock "now" the job compares against — otherwise
        // a hardcoded past due date can still be "due again" after one
        // catch-up advancement, which is a different (legitimate) scenario
        // from the same-day double-tick this test is actually checking.
        await h.TemplateRepository.AddAsync(new RecurringTransactionTemplate
        {
            UserId = UserId,
            FinanceCategoryId = 5,
            Amount = 1200m,
            Type = TransactionType.Expense,
            Frequency = RecurringFrequency.Monthly,
            NextDueDate = DateTime.UtcNow,
            IsActive = true
        });

        await h.Job.RunAsync(h.Scope);
        await h.Job.RunAsync(h.Scope);

        var transactions = await h.TransactionRepository.GetAllByUserIdAsync(UserId, null, null, null, null);
        Assert.Single(transactions);
    }

    [Fact]
    public async Task RunAsync_ignores_a_template_that_is_not_yet_due()
    {
        var h = CreateHarness();
        await h.TemplateRepository.AddAsync(new RecurringTransactionTemplate
        {
            UserId = UserId,
            FinanceCategoryId = 5,
            Amount = 1200m,
            Type = TransactionType.Expense,
            Frequency = RecurringFrequency.Monthly,
            NextDueDate = DateTime.UtcNow.AddDays(10),
            IsActive = true
        });

        await h.Job.RunAsync(h.Scope);

        var transactions = await h.TransactionRepository.GetAllByUserIdAsync(UserId, null, null, null, null);
        Assert.Empty(transactions);
    }

    [Fact]
    public async Task RunAsync_ignores_an_inactive_template_even_if_its_NextDueDate_has_passed()
    {
        var h = CreateHarness();
        await h.TemplateRepository.AddAsync(new RecurringTransactionTemplate
        {
            UserId = UserId,
            FinanceCategoryId = 5,
            Amount = 1200m,
            Type = TransactionType.Expense,
            Frequency = RecurringFrequency.Monthly,
            NextDueDate = new DateTime(2020, 1, 1),
            IsActive = false
        });

        await h.Job.RunAsync(h.Scope);

        var transactions = await h.TransactionRepository.GetAllByUserIdAsync(UserId, null, null, null, null);
        Assert.Empty(transactions);
    }
}
