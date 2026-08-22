using Perdios.Application.Common.Exceptions;
using Perdios.Application.FinanceCategories.Dtos;
using Perdios.Application.FinanceTransactions;
using Perdios.Application.FinanceTransactions.Dtos;
using Perdios.Application.Tests.TestDoubles;
using Perdios.Domain.Entities;
using Perdios.Domain.Enums;

namespace Perdios.Application.Tests;

public class FinanceTransactionServiceTests
{
    private const long UserId = 1;
    private const long OtherUserId = 2;

    private sealed record Harness(
        FinanceTransactionService Service,
        FakeFinanceTransactionRepository Repository,
        FakeFinanceCategoryRepository CategoryRepository,
        FakeBankAccountRepository BankAccountRepository,
        FakeUnitOfWork UnitOfWork);

    private static Harness CreateHarness()
    {
        var repository = new FakeFinanceTransactionRepository();
        var categoryRepository = new FakeFinanceCategoryRepository();
        var bankAccountRepository = new FakeBankAccountRepository();
        var unitOfWork = new FakeUnitOfWork();

        var service = new FinanceTransactionService(repository, categoryRepository, bankAccountRepository, unitOfWork);
        return new Harness(service, repository, categoryRepository, bankAccountRepository, unitOfWork);
    }

    private static async Task<FinanceCategoryDto> CreateCategory(Harness h, long userId = UserId, string type = TransactionType.Expense)
    {
        var category = new FinanceCategory { UserId = userId, Name = "Groceries", Type = type };
        await h.CategoryRepository.AddAsync(category);
        return new FinanceCategoryDto(category.Id, category.Name, category.Type);
    }

    [Fact]
    public async Task CreateAsync_creates_a_transaction_for_a_category_the_user_owns()
    {
        var h = CreateHarness();
        var category = await CreateCategory(h);

        var result = await h.Service.CreateAsync(UserId, new CreateFinanceTransactionRequestDto(DateTime.UtcNow, 50m, TransactionType.Expense, category.Id, null, "Weekly shop"));

        Assert.Equal(50m, result.Amount);
        Assert.Equal("Groceries", result.CategoryName);
    }

    [Fact]
    public async Task CreateAsync_throws_when_the_category_belongs_to_another_user()
    {
        var h = CreateHarness();
        var category = await CreateCategory(h, userId: OtherUserId);

        await Assert.ThrowsAsync<FinanceCategoryNotFoundException>(
            () => h.Service.CreateAsync(UserId, new CreateFinanceTransactionRequestDto(DateTime.UtcNow, 50m, TransactionType.Expense, category.Id, null, null)));
    }

    [Fact]
    public async Task CreateAsync_throws_when_the_bank_account_belongs_to_another_user()
    {
        var h = CreateHarness();
        var category = await CreateCategory(h);
        var otherAccount = await h.BankAccountRepository.AddAsync(new BankAccount { UserId = OtherUserId, BankName = "B", AccountName = "A", AccountNumberEncrypted = "x", AccountNumberLast4 = "1234", AccountType = "Savings", Currency = "USD" });

        await Assert.ThrowsAsync<BankAccountNotFoundException>(
            () => h.Service.CreateAsync(UserId, new CreateFinanceTransactionRequestDto(DateTime.UtcNow, 50m, TransactionType.Expense, category.Id, otherAccount.Id, null)));
    }

    [Fact]
    public async Task GetAllAsync_filters_by_type()
    {
        var h = CreateHarness();
        var expenseCategory = await CreateCategory(h, type: TransactionType.Expense);
        var incomeCategory = await CreateCategory(h, type: TransactionType.Income);
        await h.Service.CreateAsync(UserId, new CreateFinanceTransactionRequestDto(DateTime.UtcNow, 50m, TransactionType.Expense, expenseCategory.Id, null, null));
        await h.Service.CreateAsync(UserId, new CreateFinanceTransactionRequestDto(DateTime.UtcNow, 2000m, TransactionType.Income, incomeCategory.Id, null, null));

        var incomeOnly = await h.Service.GetAllAsync(UserId, null, null, null, TransactionType.Income);

        var transaction = Assert.Single(incomeOnly);
        Assert.Equal(2000m, transaction.Amount);
    }

    [Fact]
    public async Task GetAllAsync_filters_by_date_range()
    {
        var h = CreateHarness();
        var category = await CreateCategory(h);
        await h.Service.CreateAsync(UserId, new CreateFinanceTransactionRequestDto(new DateTime(2026, 1, 15), 10m, TransactionType.Expense, category.Id, null, null));
        await h.Service.CreateAsync(UserId, new CreateFinanceTransactionRequestDto(new DateTime(2026, 3, 15), 20m, TransactionType.Expense, category.Id, null, null));

        var results = await h.Service.GetAllAsync(UserId, new DateTime(2026, 3, 1), new DateTime(2026, 3, 31), null, null);

        var transaction = Assert.Single(results);
        Assert.Equal(20m, transaction.Amount);
    }

    [Fact]
    public async Task DeleteAsync_throws_NotFound_for_another_users_transaction()
    {
        var h = CreateHarness();
        var category = await CreateCategory(h);
        var transaction = await h.Service.CreateAsync(UserId, new CreateFinanceTransactionRequestDto(DateTime.UtcNow, 50m, TransactionType.Expense, category.Id, null, null));

        await Assert.ThrowsAsync<FinanceTransactionNotFoundException>(() => h.Service.DeleteAsync(OtherUserId, transaction.Id));
    }
}
