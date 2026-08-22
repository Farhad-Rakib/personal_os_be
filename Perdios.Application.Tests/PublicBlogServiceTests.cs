using Perdios.Application.BlogPosts;
using Perdios.Application.BlogPosts.Dtos;
using Perdios.Application.Common.Exceptions;
using Perdios.Application.Public;
using Perdios.Application.Tests.TestDoubles;
using Perdios.Domain.Enums;

namespace Perdios.Application.Tests;

public class PublicBlogServiceTests
{
    private sealed record Harness(BlogPostService AdminService, PublicBlogService PublicService, FakeBlogPostRepository Repository);

    private static Harness CreateHarness()
    {
        var repository = new FakeBlogPostRepository();
        var tagRepository = new FakeTagRepository();
        var unitOfWork = new FakeUnitOfWork();
        var adminService = new BlogPostService(repository, tagRepository, unitOfWork);
        var publicService = new PublicBlogService(repository);
        return new Harness(adminService, publicService, repository);
    }

    [Fact]
    public async Task GetPublishedPostsAsync_excludes_drafts_from_the_listing()
    {
        var h = CreateHarness();
        await h.AdminService.CreateAsync(new CreateBlogPostRequestDto("Draft Post", "draft-post", "...", BlogPostStatus.Draft, null));
        await h.AdminService.CreateAsync(new CreateBlogPostRequestDto("Published Post", "published-post", "...", BlogPostStatus.Published, null));

        var page = await h.PublicService.GetPublishedPostsAsync(1, 10);

        var post = Assert.Single(page.Items);
        Assert.Equal("published-post", post.Slug);
    }

    [Fact]
    public async Task GetPublishedPostBySlugAsync_throws_NotFound_for_a_draft_post_even_though_it_exists()
    {
        var h = CreateHarness();
        await h.AdminService.CreateAsync(new CreateBlogPostRequestDto("Draft Post", "draft-post", "...", BlogPostStatus.Draft, null));

        await Assert.ThrowsAsync<BlogPostNotFoundException>(() => h.PublicService.GetPublishedPostBySlugAsync("draft-post"));
    }

    [Fact]
    public async Task GetPublishedPostBySlugAsync_throws_NotFound_for_a_slug_that_does_not_exist_at_all()
    {
        var h = CreateHarness();

        await Assert.ThrowsAsync<BlogPostNotFoundException>(() => h.PublicService.GetPublishedPostBySlugAsync("does-not-exist"));
    }

    [Fact]
    public async Task GetPublishedPostBySlugAsync_returns_full_content_for_a_published_post()
    {
        var h = CreateHarness();
        await h.AdminService.CreateAsync(new CreateBlogPostRequestDto("Published Post", "published-post", "Full content here.", BlogPostStatus.Published, ["dotnet"]));

        var post = await h.PublicService.GetPublishedPostBySlugAsync("published-post");

        Assert.Equal("Full content here.", post.Content);
        Assert.Contains("dotnet", post.Tags);
    }

    [Fact]
    public async Task GetPublishedPostsAsync_paginates()
    {
        var h = CreateHarness();
        for (var i = 1; i <= 15; i++)
        {
            await h.AdminService.CreateAsync(new CreateBlogPostRequestDto($"Post {i}", $"post-{i}", "...", BlogPostStatus.Published, null));
        }

        var firstPage = await h.PublicService.GetPublishedPostsAsync(1, 10);
        var secondPage = await h.PublicService.GetPublishedPostsAsync(2, 10);

        Assert.Equal(10, firstPage.Items.Count);
        Assert.Equal(5, secondPage.Items.Count);
        Assert.Equal(15, firstPage.TotalCount);
    }
}
