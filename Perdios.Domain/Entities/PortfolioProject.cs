namespace Perdios.Domain.Entities;

public sealed class PortfolioProject : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? LinkUrl { get; set; }
    public string? RepoUrl { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsFeatured { get; set; }

    /// <summary>Comma-separated — no join table, per the DB design (no cross-filtering requirement).</summary>
    public string? TechTags { get; set; }

    public int DisplayOrder { get; set; }
}
