using Perdios.Application.Common.Exceptions;
using Perdios.Application.FinanceCategories;
using Perdios.Application.FinanceCategories.Dtos;
using Perdios.Application.Tests.TestDoubles;
using Perdios.Domain.Enums;

namespace Perdios.Application.Tests;

public class FinanceCategoryServiceTests
{
    private const long UserId = 1;
    private const long OtherUserId = 2;

    private sealed record Harness(FinanceCategoryService Service, FakeFinanceCategoryRepository Repository, FakeUnitOfWork UnitOfWork);

    private static Harness CreateHarness()
    {
        var repository = new FakeFinanceCategoryRepository();
        var unitOfWork = new FakeUnitOfWork();
        return new Harness(new FinanceCategoryService(repository, unitOfWork), repository, unitOfWork);
    }

    [Fact]
    public async Task CreateAsync_creates_a_category()
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(UserId, new CreateFinanceCategoryRequestDto("Groceries", TransactionType.Expense));

        Assert.Equal("Groceries", result.Name);
        Assert.Equal(TransactionType.Expense, result.Type);
    }

    [Fact]
    public async Task GetAllAsync_only_returns_the_requesting_users_categories()
    {
        var h = CreateHarness();
        await h.Service.CreateAsync(UserId, new CreateFinanceCategoryRequestDto("Salary", TransactionType.Income));
        await h.Service.CreateAsync(OtherUserId, new CreateFinanceCategoryRequestDto("Salary", TransactionType.Income));

        var categories = await h.Service.GetAllAsync(UserId);

        Assert.Single(categories);
    }

    [Fact]
    public async Task DeleteAsync_removes_a_category_that_is_not_in_use()
    {
        var h = CreateHarness();
        var category = await h.Service.CreateAsync(UserId, new CreateFinanceCategoryRequestDto("Groceries", TransactionType.Expense));

        await h.Service.DeleteAsync(UserId, category.Id);

        Assert.Empty(await h.Service.GetAllAsync(UserId));
    }

    [Fact]
    public async Task DeleteAsync_throws_when_the_category_is_referenced_by_a_transaction_or_template()
    {
        var h = CreateHarness();
        var category = await h.Service.CreateAsync(UserId, new CreateFinanceCategoryRequestDto("Groceries", TransactionType.Expense));
        h.Repository.InUseCategoryIds.Add(category.Id);

        await Assert.ThrowsAsync<FinanceCategoryInUseException>(() => h.Service.DeleteAsync(UserId, category.Id));

        Assert.Single(await h.Service.GetAllAsync(UserId));
    }

    [Fact]
    public async Task UpdateAsync_throws_NotFound_for_another_users_category()
    {
        var h = CreateHarness();
        var category = await h.Service.CreateAsync(UserId, new CreateFinanceCategoryRequestDto("Groceries", TransactionType.Expense));

        await Assert.ThrowsAsync<FinanceCategoryNotFoundException>(
            () => h.Service.UpdateAsync(OtherUserId, category.Id, new UpdateFinanceCategoryRequestDto("Renamed", TransactionType.Expense)));
    }
}
