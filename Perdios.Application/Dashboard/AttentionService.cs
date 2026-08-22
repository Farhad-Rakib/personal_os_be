using Perdios.Application.Common.Interfaces;
using Perdios.Application.Dashboard.Dtos;
using Perdios.Domain.Enums;

namespace Perdios.Application.Dashboard;

/// <summary>
/// Aggregates "what needs my attention" across every module by reading
/// (read-only) from each module's existing repository — no new tables
/// for the items themselves, only for the notification dedup log
/// (AttentionCheckLog). Shared by the Dashboard's passive feed and the
/// AttentionNotificationJob's proactive push, per the task group's
/// "one engine, two surfaces" design.
/// </summary>
public sealed class AttentionService : IAttentionService
{
    private readonly ICardRepository _cardRepository;
    private readonly IPropertyDocumentRepository _propertyDocumentRepository;
    private readonly IInvestmentRepository _investmentRepository;
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IRecurringTransactionTemplateRepository _recurringTemplateRepository;

    public AttentionService(
        ICardRepository cardRepository,
        IPropertyDocumentRepository propertyDocumentRepository,
        IInvestmentRepository investmentRepository,
        IInvoiceRepository invoiceRepository,
        IRecurringTransactionTemplateRepository recurringTemplateRepository)
    {
        _cardRepository = cardRepository;
        _propertyDocumentRepository = propertyDocumentRepository;
        _investmentRepository = investmentRepository;
        _invoiceRepository = invoiceRepository;
        _recurringTemplateRepository = recurringTemplateRepository;
    }

    public async Task<IReadOnlyList<AttentionItemDto>> GetAttentionItemsAsync(long userId, int lookaheadDays, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var horizon = now.Date.AddDays(lookaheadDays);
        var items = new List<AttentionItemDto>();

        var cards = await _cardRepository.GetAllByUserIdAsync(userId, cancellationToken);
        foreach (var card in cards)
        {
            var expiresAt = new DateTime(card.ExpiryYear, card.ExpiryMonth, 1).AddMonths(1).AddDays(-1);
            if (expiresAt <= horizon)
            {
                items.Add(new AttentionItemDto(
                    AttentionSourceType.Card,
                    card.Id,
                    $"{card.CardNetwork} card ending {card.CardNumberLast4} expires {card.ExpiryMonth:D2}/{card.ExpiryYear}",
                    expiresAt,
                    AttentionCategory.CardsExpiring));
            }
        }

        var documents = await _propertyDocumentRepository.GetAllByUserIdAsync(userId, null, cancellationToken);
        foreach (var document in documents)
        {
            if (document.ExpiryDate.HasValue && document.ExpiryDate.Value <= horizon)
            {
                items.Add(new AttentionItemDto(
                    AttentionSourceType.PropertyDocument,
                    document.Id,
                    $"{document.Title} expires",
                    document.ExpiryDate.Value,
                    AttentionCategory.DocumentsExpiring));
            }
        }

        var investments = await _investmentRepository.GetAllByUserIdAsync(userId, null, cancellationToken);
        foreach (var investment in investments)
        {
            if (investment.MaturityDate.HasValue && investment.MaturityDate.Value <= horizon)
            {
                items.Add(new AttentionItemDto(
                    AttentionSourceType.Investment,
                    investment.Id,
                    $"{investment.InstitutionName} {investment.Type} matures",
                    investment.MaturityDate.Value,
                    AttentionCategory.InvestmentsMaturing));
            }
        }

        var invoices = await _invoiceRepository.GetAllByUserIdAsync(userId, cancellationToken);
        foreach (var invoice in invoices)
        {
            var isOverdue = invoice.DueDate.Date < now.Date && invoice.Status != InvoiceStatus.Paid;
            if (isOverdue)
            {
                items.Add(new AttentionItemDto(
                    AttentionSourceType.Invoice,
                    invoice.Id,
                    $"Invoice {invoice.InvoiceNumber} is overdue",
                    invoice.DueDate,
                    AttentionCategory.InvoicesOverdue));
            }
        }

        var templates = await _recurringTemplateRepository.GetAllByUserIdAsync(userId, cancellationToken);
        foreach (var template in templates)
        {
            if (template.IsActive && template.NextDueDate <= horizon)
            {
                items.Add(new AttentionItemDto(
                    AttentionSourceType.RecurringTransactionTemplate,
                    template.Id,
                    $"{(string.IsNullOrWhiteSpace(template.Description) ? template.Type : template.Description)} due",
                    template.NextDueDate,
                    AttentionCategory.BillsDue));
            }
        }

        return items.OrderBy(x => x.DueDate).ToList();
    }
}
