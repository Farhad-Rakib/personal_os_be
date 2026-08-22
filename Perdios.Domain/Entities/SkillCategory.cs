namespace Perdios.Domain.Entities;

public sealed class SkillCategory : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    /// <summary>Comma-separated — no join table, matches PortfolioProject.TechTags.</summary>
    public string Skills { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }
}
