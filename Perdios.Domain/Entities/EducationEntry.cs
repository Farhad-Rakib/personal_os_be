namespace Perdios.Domain.Entities;

public sealed class EducationEntry : BaseEntity
{
    public string Degree { get; set; } = string.Empty;
    public string Institution { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string StartLabel { get; set; } = string.Empty;
    public string? EndLabel { get; set; }
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
}
