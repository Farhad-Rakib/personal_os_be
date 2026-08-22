using Perdios.Application.Common.Exceptions;
using Perdios.Application.RecurringTransactionTemplates;
using Perdios.Application.RecurringTransactionTemplates.Dtos;
using Perdios.Application.Tests.TestDoubles;
using Perdios.Domain.Entities;
using Perdios.Domain.Enums;

namespace Perdios.Application.Tests;

public class RecurringTransactionTemplateServiceTests
{
    private const long UserId = 1;
    private const long OtherUserId = 2;

    private sealed record Harness(
        RecurringTransactionTemplateService Service,
        FakeRecurringTransactionTemplateRepository Repository,
        FakeFinanceCategoryRepository CategoryRepository,
        FakeBankAccountRepository BankAccountRepository,
        FakeUnitOfWork UnitOfWork);

    private static Harness CreateHarness()
    {
        var repository = new FakeRecurringTransactionTemplateRepository();
        var categoryRepository = new FakeFinanceCategoryRepository();
        var bankAccountRepository = new FakeBankAccountRepository();
        var unitOfWork = new FakeUnitOfWork();

        var service = new RecurringTransactionTemplateService(repository, categoryRepository, bankAccountRepository, unitOfWork);
        return new Harness(service, repository, categoryRepository, bankAccountRepository, unitOfWork);
    }

    private static async Task<long> CreateCategoryId(Harness h, long userId = UserId)
    {
        var category = await h.CategoryRepository.AddAsync(new FinanceCategory { UserId = userId, Name = "Rent", Type = TransactionType.Expense });
        return category.Id;
    }

    [Fact]
    public async Task CreateAsync_creates_a_template()
    {
        var h = CreateHarness();
        var categoryId = await CreateCategoryId(h);
        var dueDate = new DateTime(2026, 9, 1);

        var result = await h.Service.CreateAsync(UserId, new CreateRecurringTransactionTemplateRequestDto(
            categoryId, null, 1200m, TransactionType.Expense, "Rent", RecurringFrequency.Monthly, dueDate, true));

        Assert.Equal(1200m, result.Amount);
        Assert.Equal(dueDate, result.NextDueDate);
        Assert.True(result.IsActive);
    }

    [Fact]
    public async Task CreateAsync_throws_when_the_category_belongs_to_another_user()
    {
        var h = CreateHarness();
        var categoryId = await CreateCategoryId(h, userId: OtherUserId);

        await Assert.ThrowsAsync<FinanceCategoryNotFoundException>(() => h.Service.CreateAsync(
            UserId, new CreateRecurringTransactionTemplateRequestDto(categoryId, null, 1200m, TransactionType.Expense, null, RecurringFrequency.Monthly, DateTime.UtcNow, true)));
    }

    [Fact]
    public async Task UpdateAsync_can_deactivate_a_template()
    {
        var h = CreateHarness();
        var categoryId = await CreateCategoryId(h);
        var template = await h.Service.CreateAsync(UserId, new CreateRecurringTransactionTemplateRequestDto(
            categoryId, null, 1200m, TransactionType.Expense, "Rent", RecurringFrequency.Monthly, DateTime.UtcNow, true));

        var updated = await h.Service.UpdateAsync(UserId, template.Id, new UpdateRecurringTransactionTemplateRequestDto(
            categoryId, null, 1200m, TransactionType.Expense, "Rent", RecurringFrequency.Monthly, template.NextDueDate, false));

        Assert.False(updated.IsActive);
    }

    [Fact]
    public async Task DeleteAsync_throws_NotFound_for_another_users_template()
    {
        var h = CreateHarness();
        var categoryId = await CreateCategoryId(h);
        var template = await h.Service.CreateAsync(UserId, new CreateRecurringTransactionTemplateRequestDto(
            categoryId, null, 1200m, TransactionType.Expense, null, RecurringFrequency.Monthly, DateTime.UtcNow, true));

        await Assert.ThrowsAsync<RecurringTransactionTemplateNotFoundException>(() => h.Service.DeleteAsync(OtherUserId, template.Id));
    }
}
