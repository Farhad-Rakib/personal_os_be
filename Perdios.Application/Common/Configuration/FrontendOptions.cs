namespace Perdios.Application.Common.Configuration;

/// <summary>
/// The public SPA's own origin — distinct from the API's origin. Needed
/// wherever backend-generated content (e.g. the RSS feed) must link back
/// to a page the SPA renders, since that's a different host than the one
/// serving this request.
/// </summary>
public sealed class FrontendOptions
{
    public const string SectionName = "Frontend";

    public string BaseUrl { get; set; } = "http://localhost:5173";
}
