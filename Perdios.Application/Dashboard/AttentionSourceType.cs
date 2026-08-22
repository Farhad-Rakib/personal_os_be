namespace Perdios.Application.Dashboard;

/// <summary>
/// Identifies which module an AttentionItemDto/notification came from —
/// also the dedup key component stored on AttentionCheckLog, so these
/// values are persisted and must not be renamed once shipped.
/// </summary>
public static class AttentionSourceType
{
    public const string Card = "Card";
    public const string PropertyDocument = "PropertyDocument";
    public const string Investment = "Investment";
    public const string Invoice = "Invoice";
    public const string RecurringTransactionTemplate = "RecurringTransactionTemplate";
}
