using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perdios.Api.Common;
using Perdios.Application.Public;
using Perdios.Application.Public.Dtos;

namespace Perdios.Api.Controllers.Public;

/// <summary>
/// Public, anonymous surface for the blog — the ONE intentional exception
/// to "every action has a policy" in this codebase. Explicit
/// [AllowAnonymous] on every action (not just relying on the absence of
/// [Authorize], and not a class-level fallback) so this is unmistakably
/// deliberate to a future reader — never "fix" this by adding
/// authorization here. Route lives under api/v1/public/... specifically
/// so the public/private boundary is visible in the URL, not just in
/// attribute placement. Draft posts are filtered out at the repository
/// query level (IBlogPostRepository.GetPublishedPagedAsync/
/// GetPublishedBySlugAsync), not here — this controller has no way to
/// see a draft's data at all, by construction.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/public/blog-posts")]
public sealed class PublicBlogController : ControllerBase
{
    private readonly IPublicBlogService _publicBlogService;
    private readonly IRssFeedService _rssFeedService;

    public PublicBlogController(IPublicBlogService publicBlogService, IRssFeedService rssFeedService)
    {
        _publicBlogService = publicBlogService;
        _rssFeedService = rssFeedService;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<PublicBlogPostPageDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var posts = await _publicBlogService.GetPublishedPostsAsync(page, pageSize, cancellationToken);
        return Ok(ApiResponse<PublicBlogPostPageDto>.SuccessResponse(posts, "Blog posts retrieved successfully"));
    }

    [HttpGet("{slug}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<PublicBlogPostDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBySlug(string slug, CancellationToken cancellationToken)
    {
        var post = await _publicBlogService.GetPublishedPostBySlugAsync(slug, cancellationToken);
        return Ok(ApiResponse<PublicBlogPostDto>.SuccessResponse(post, "Blog post retrieved successfully"));
    }

    [HttpGet("rss")]
    [AllowAnonymous]
    public async Task<IActionResult> GetRss(CancellationToken cancellationToken)
    {
        var xml = await _rssFeedService.GenerateBlogFeedAsync(cancellationToken);
        return Content(xml, "application/rss+xml; charset=utf-8");
    }
}
