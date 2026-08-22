namespace Perdios.Domain.Entities;

public sealed class WorkExperience : BaseEntity
{
    public string Role { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string StartLabel { get; set; } = string.Empty;

    /// <summary>Null/empty means "Present".</summary>
    public string? EndLabel { get; set; }

    public string? Description { get; set; }

    /// <summary>Comma-separated — no join table, matches PortfolioProject.TechTags.</summary>
    public string? TechTags { get; set; }

    public int DisplayOrder { get; set; }
}
