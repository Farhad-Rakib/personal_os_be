namespace Perdios.Application.Dashboard;

/// <summary>
/// Human-facing grouping label for the Dashboard's attention feed —
/// distinct from AttentionSourceType, which is the technical source
/// module. Multiple source types could in principle share a category;
/// today each maps to exactly one.
/// </summary>
public static class AttentionCategory
{
    public const string BillsDue = "BillsDue";
    public const string CardsExpiring = "CardsExpiring";
    public const string DocumentsExpiring = "DocumentsExpiring";
    public const string InvestmentsMaturing = "InvestmentsMaturing";
    public const string InvoicesOverdue = "InvoicesOverdue";
}
