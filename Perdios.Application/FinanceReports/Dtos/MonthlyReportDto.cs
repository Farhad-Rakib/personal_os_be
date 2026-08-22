namespace Perdios.Application.FinanceReports.Dtos;

public sealed record CategoryTotalDto(long CategoryId, string Name, decimal Total);

public sealed record MonthlyReportDto(decimal TotalIncome, decimal TotalExpense, IReadOnlyList<CategoryTotalDto> ByCategory);
