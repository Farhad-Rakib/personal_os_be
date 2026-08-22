namespace Perdios.Domain.Entities;

/// <summary>Single row — no UserId, this is site-wide content for a single-owner product.</summary>
public sealed class AboutPageContent : BaseEntity
{
    public string Content { get; set; } = string.Empty;
}
