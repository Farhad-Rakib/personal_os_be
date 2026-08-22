namespace Perdios.Application.Common;

/// <summary>
/// The shared "how soon counts as soon" lookahead window used by every
/// module's IsExpiringSoon/IsOverdue-style flag, the Dashboard attention
/// feed (Group 10), and the notification job — see decisions.md for the
/// rationale (60 days, one shared constant instead of three independently
/// tunable ones). Group 10 should reuse this same constant rather than
/// redefining it.
/// </summary>
public static class AttentionWindow
{
    public const int LookaheadDays = 60;
}
