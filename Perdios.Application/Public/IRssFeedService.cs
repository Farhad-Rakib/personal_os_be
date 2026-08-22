namespace Perdios.Application.Public;

public interface IRssFeedService
{
    /// <summary>Returns a complete RSS 2.0 XML document as a string.</summary>
    Task<string> GenerateBlogFeedAsync(CancellationToken cancellationToken = default);
}
