using Microsoft.Extensions.DependencyInjection;
using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;
using Perdios.Domain.Enums;

namespace Perdios.Application.RecurringTransactionTemplates;

/// <summary>
/// For every active template whose NextDueDate has arrived, creates the
/// due FinanceTransaction and advances NextDueDate by the template's
/// Frequency, all in one SaveChangesAsync call. Advancing the date before
/// committing (rather than after) is what makes this idempotent per tick:
/// a second tick's query for "NextDueDate &lt;= today" no longer matches a
/// template whose date has already moved into the future, so two ticks
/// can never generate two transactions from the same due template.
/// </summary>
public sealed class RecurringTransactionGenerationJob : IScheduledJob
{
    public async Task RunAsync(IServiceProvider scope, CancellationToken cancellationToken = default)
    {
        var templateRepository = scope.GetRequiredService<IRecurringTransactionTemplateRepository>();
        var transactionRepository = scope.GetRequiredService<IFinanceTransactionRepository>();
        var unitOfWork = scope.GetRequiredService<IUnitOfWork>();

        var dueTemplates = await templateRepository.GetDueTemplatesAsync(DateTime.UtcNow, cancellationToken);
        if (dueTemplates.Count == 0)
            return;

        foreach (var template in dueTemplates)
        {
            var transaction = new FinanceTransaction
            {
                UserId = template.UserId,
                Date = template.NextDueDate,
                Amount = template.Amount,
                Type = template.Type,
                FinanceCategoryId = template.FinanceCategoryId,
                BankAccountId = template.BankAccountId,
                Description = template.Description,
                RecurringTemplateId = template.Id
            };

            template.NextDueDate = AdvanceDueDate(template.NextDueDate, template.Frequency);

            templateRepository.Update(template);
            await transactionRepository.AddAsync(transaction, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static DateTime AdvanceDueDate(DateTime current, string frequency) => frequency switch
    {
        RecurringFrequency.Weekly => current.AddDays(7),
        RecurringFrequency.Monthly => current.AddMonths(1),
        RecurringFrequency.Yearly => current.AddYears(1),
        _ => throw new ArgumentOutOfRangeException(nameof(frequency), frequency, "Unsupported recurring frequency.")
    };
}
