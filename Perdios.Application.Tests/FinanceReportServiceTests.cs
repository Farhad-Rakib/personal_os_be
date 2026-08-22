using Perdios.Application.FinanceReports;
using Perdios.Application.Tests.TestDoubles;
using Perdios.Domain.Entities;
using Perdios.Domain.Enums;

namespace Perdios.Application.Tests;

public class FinanceReportServiceTests
{
    private const long UserId = 1;

    private static async Task<FakeFinanceTransactionRepository> SeedAsync()
    {
        var repository = new FakeFinanceTransactionRepository();
        var groceries = new FinanceCategory { Id = 1, UserId = UserId, Name = "Groceries", Type = TransactionType.Expense };
        var rent = new FinanceCategory { Id = 2, UserId = UserId, Name = "Rent", Type = TransactionType.Expense };
        var salary = new FinanceCategory { Id = 3, UserId = UserId, Name = "Salary", Type = TransactionType.Income };

        await repository.AddAsync(new FinanceTransaction { UserId = UserId, Date = new DateTime(2026, 3, 5), Amount = 100m, Type = TransactionType.Expense, FinanceCategoryId = groceries.Id, FinanceCategory = groceries });
        await repository.AddAsync(new FinanceTransaction { UserId = UserId, Date = new DateTime(2026, 3, 10), Amount = 50m, Type = TransactionType.Expense, FinanceCategoryId = groceries.Id, FinanceCategory = groceries });
        await repository.AddAsync(new FinanceTransaction { UserId = UserId, Date = new DateTime(2026, 3, 1), Amount = 1500m, Type = TransactionType.Expense, FinanceCategoryId = rent.Id, FinanceCategory = rent });
        await repository.AddAsync(new FinanceTransaction { UserId = UserId, Date = new DateTime(2026, 3, 25), Amount = 3000m, Type = TransactionType.Income, FinanceCategoryId = salary.Id, FinanceCategory = salary });
        // Outside the requested month — must not be counted.
        await repository.AddAsync(new FinanceTransaction { UserId = UserId, Date = new DateTime(2026, 4, 1), Amount = 9999m, Type = TransactionType.Expense, FinanceCategoryId = groceries.Id, FinanceCategory = groceries });

        return repository;
    }

    [Fact]
    public async Task GetMonthlyAsync_totals_match_a_manual_sum_grouped_by_category()
    {
        var repository = await SeedAsync();
        var service = new FinanceReportService(repository);

        var report = await service.GetMonthlyAsync(UserId, 2026, 3);

        Assert.Equal(3000m, report.TotalIncome);
        Assert.Equal(1650m, report.TotalExpense);

        var groceries = report.ByCategory.Single(c => c.Name == "Groceries");
        Assert.Equal(150m, groceries.Total);

        var rent = report.ByCategory.Single(c => c.Name == "Rent");
        Assert.Equal(1500m, rent.Total);
    }

    [Fact]
    public async Task GetMonthlyAsync_excludes_transactions_outside_the_requested_month()
    {
        var repository = await SeedAsync();
        var service = new FinanceReportService(repository);

        var report = await service.GetMonthlyAsync(UserId, 2026, 3);
        var total = report.TotalExpense + report.TotalIncome;

        Assert.DoesNotContain(report.ByCategory, c => c.Total == 9999m);
        Assert.Equal(4650m, total);
    }
}
