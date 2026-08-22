namespace Perdios.Domain.Entities;

/// <summary>
/// A pure composite-key join row (BlogPostId, TagId) — deliberately not a
/// BaseEntity: the DB design calls for no Id/audit columns here, just the
/// two FKs.
/// </summary>
public sealed class BlogPostTag
{
    public long BlogPostId { get; set; }
    public long TagId { get; set; }

    public BlogPost BlogPost { get; set; } = null!;
    public Tag Tag { get; set; } = null!;
}
