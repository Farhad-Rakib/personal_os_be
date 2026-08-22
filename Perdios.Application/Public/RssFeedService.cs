using System.Xml.Linq;
using Microsoft.Extensions.Options;
using Perdios.Application.Common.Configuration;
using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;

namespace Perdios.Application.Public;

public sealed class RssFeedService : IRssFeedService
{
    private const int MaxItems = 50;
    private const string FeedTitle = "Blog";
    private const string FeedDescription = "Thoughts, ideas, and learnings from my journey in technology and software development.";

    private readonly IBlogPostRepository _blogPostRepository;
    private readonly FrontendOptions _frontendOptions;

    public RssFeedService(IBlogPostRepository blogPostRepository, IOptions<FrontendOptions> frontendOptions)
    {
        _blogPostRepository = blogPostRepository;
        _frontendOptions = frontendOptions.Value;
    }

    public async Task<string> GenerateBlogFeedAsync(CancellationToken cancellationToken = default)
    {
        var (posts, _) = await _blogPostRepository.GetPublishedPagedAsync(1, MaxItems, cancellationToken);
        var baseUrl = _frontendOptions.BaseUrl.TrimEnd('/');
        var blogUrl = $"{baseUrl}/blog";

        var channel = new XElement("channel",
            new XElement("title", FeedTitle),
            new XElement("link", blogUrl),
            new XElement("description", FeedDescription),
            new XElement("lastBuildDate", DateTime.UtcNow.ToString("R")),
            posts.Select(post => BuildItem(post, baseUrl)));

        var rss = new XElement("rss", new XAttribute("version", "2.0"), channel);
        return new XDocument(new XDeclaration("1.0", "utf-8", null), rss).ToString();
    }

    private static XElement BuildItem(BlogPost post, string baseUrl)
    {
        var postUrl = $"{baseUrl}/blog/{post.Slug}";

        var item = new XElement("item",
            new XElement("title", post.Title),
            new XElement("link", postUrl),
            new XElement("guid", postUrl),
            new XElement("pubDate", (post.PublishedAt ?? post.CreatedAt).ToString("R")));

        foreach (var tagName in post.BlogPostTags.Select(bpt => bpt.Tag.Name))
        {
            item.Add(new XElement("category", tagName));
        }

        return item;
    }
}
