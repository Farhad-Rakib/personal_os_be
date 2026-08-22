using Perdios.Application.FinanceReports.Dtos;

namespace Perdios.Application.FinanceReports;

public interface IFinanceReportService
{
    Task<MonthlyReportDto> GetMonthlyAsync(long userId, int year, int month, CancellationToken cancellationToken = default);
}
