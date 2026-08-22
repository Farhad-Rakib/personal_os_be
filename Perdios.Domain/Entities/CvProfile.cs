namespace Perdios.Domain.Entities;

/// <summary>Single row — no UserId, this is site-wide content for a single-owner product.</summary>
public sealed class CvProfile : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public string? ResumeUrl { get; set; }
}
