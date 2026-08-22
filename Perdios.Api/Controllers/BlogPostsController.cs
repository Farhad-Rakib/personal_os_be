using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perdios.Api.Common;
using Perdios.Application.BlogPosts;
using Perdios.Application.BlogPosts.Dtos;
using Perdios.Application.Security;

namespace Perdios.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public sealed class BlogPostsController : ControllerBase
{
    private readonly IBlogPostService _blogPostService;
    private readonly IValidator<CreateBlogPostRequestDto> _createValidator;
    private readonly IValidator<UpdateBlogPostRequestDto> _updateValidator;

    public BlogPostsController(
        IBlogPostService blogPostService,
        IValidator<CreateBlogPostRequestDto> createValidator,
        IValidator<UpdateBlogPostRequestDto> updateValidator)
    {
        _blogPostService = blogPostService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    [Authorize(Policy = Permissions.BlogPostsRead)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<BlogPostDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var posts = await _blogPostService.GetAllAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<BlogPostDto>>.SuccessResponse(posts, "Blog posts retrieved successfully"));
    }

    [HttpGet("{id:long}")]
    [Authorize(Policy = Permissions.BlogPostsRead)]
    [ProducesResponseType(typeof(ApiResponse<BlogPostDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var post = await _blogPostService.GetByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<BlogPostDto>.SuccessResponse(post, "Blog post retrieved successfully"));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.BlogPostsCreate)]
    [ProducesResponseType(typeof(ApiResponse<BlogPostDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateBlogPostRequestDto request, CancellationToken cancellationToken)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);
        var post = await _blogPostService.CreateAsync(request, cancellationToken);
        return Ok(ApiResponse<BlogPostDto>.SuccessResponse(post, "Blog post created successfully"));
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = Permissions.BlogPostsUpdate)]
    [ProducesResponseType(typeof(ApiResponse<BlogPostDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateBlogPostRequestDto request, CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        var post = await _blogPostService.UpdateAsync(id, request, cancellationToken);
        return Ok(ApiResponse<BlogPostDto>.SuccessResponse(post, "Blog post updated successfully"));
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = Permissions.BlogPostsDelete)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await _blogPostService.DeleteAsync(id, cancellationToken);
        return Ok(ApiResponse.SuccessResponse("Blog post deleted successfully"));
    }
}
