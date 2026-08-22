using Perdios.Application.Common.Interfaces;
using Perdios.Application.FinanceReports.Dtos;
using Perdios.Domain.Enums;

namespace Perdios.Application.FinanceReports;

public sealed class FinanceReportService : IFinanceReportService
{
    private readonly IFinanceTransactionRepository _financeTransactionRepository;

    public FinanceReportService(IFinanceTransactionRepository financeTransactionRepository)
    {
        _financeTransactionRepository = financeTransactionRepository;
    }

    public async Task<MonthlyReportDto> GetMonthlyAsync(long userId, int year, int month, CancellationToken cancellationToken = default)
    {
        var from = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var to = from.AddMonths(1).AddTicks(-1);

        var transactions = await _financeTransactionRepository.GetAllByUserIdAsync(userId, from, to, null, null, cancellationToken);

        var totalIncome = transactions.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
        var totalExpense = transactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);

        var byCategory = transactions
            .GroupBy(t => new { t.FinanceCategoryId, CategoryName = t.FinanceCategory?.Name ?? string.Empty })
            .Select(g => new CategoryTotalDto(g.Key.FinanceCategoryId, g.Key.CategoryName, g.Sum(t => t.Amount)))
            .OrderByDescending(c => c.Total)
            .ToList();

        return new MonthlyReportDto(totalIncome, totalExpense, byCategory);
    }
}
