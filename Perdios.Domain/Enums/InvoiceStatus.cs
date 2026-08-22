namespace Perdios.Domain.Enums;

/// <summary>
/// "Overdue" is deliberately not a stored status here — the task group
/// computes it server-side as InvoiceDto.IsOverdue (DueDate &lt; today
/// &amp;&amp; Status != Paid) rather than persisting a 4th status value,
/// so it's always consistent with the current date rather than going
/// stale.
/// </summary>
public static class InvoiceStatus
{
    public const string Draft = "Draft";
    public const string Sent = "Sent";
    public const string Paid = "Paid";
}
