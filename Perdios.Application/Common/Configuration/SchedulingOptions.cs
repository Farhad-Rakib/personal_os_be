namespace Perdios.Application.Common.Configuration;

public sealed class SchedulingOptions
{
    public const string SectionName = "Scheduling";

    public int TickIntervalMinutes { get; set; } = 60;
}
