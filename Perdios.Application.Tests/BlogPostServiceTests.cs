using Perdios.Application.BlogPosts;
using Perdios.Application.BlogPosts.Dtos;
using Perdios.Application.Common.Exceptions;
using Perdios.Application.Tests.TestDoubles;
using Perdios.Domain.Enums;

namespace Perdios.Application.Tests;

public class BlogPostServiceTests
{
    private sealed record Harness(BlogPostService Service, FakeBlogPostRepository Repository, FakeTagRepository TagRepository, FakeUnitOfWork UnitOfWork);

    private static Harness CreateHarness()
    {
        var repository = new FakeBlogPostRepository();
        var tagRepository = new FakeTagRepository();
        var unitOfWork = new FakeUnitOfWork();
        return new Harness(new BlogPostService(repository, tagRepository, unitOfWork), repository, tagRepository, unitOfWork);
    }

    private static CreateBlogPostRequestDto ValidCreateRequest(string? slug = null, string status = BlogPostStatus.Draft, IReadOnlyList<string>? tags = null) =>
        new("My First Post!", slug, "Hello world.", status, tags);

    [Fact]
    public async Task CreateAsync_auto_generates_a_url_safe_slug_from_the_title_when_none_is_provided()
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(ValidCreateRequest());

        Assert.Equal("my-first-post", result.Slug);
    }

    [Fact]
    public async Task CreateAsync_respects_a_manually_provided_slug()
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(ValidCreateRequest(slug: "custom-slug"));

        Assert.Equal("custom-slug", result.Slug);
    }

    [Fact]
    public async Task CreateAsync_throws_when_the_slug_is_already_taken()
    {
        var h = CreateHarness();
        await h.Service.CreateAsync(ValidCreateRequest(slug: "hello-world"));

        await Assert.ThrowsAsync<DuplicateSlugException>(() => h.Service.CreateAsync(ValidCreateRequest(slug: "hello-world")));
    }

    [Fact]
    public async Task CreateAsync_sets_PublishedAt_when_created_directly_as_Published()
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(ValidCreateRequest(status: BlogPostStatus.Published));

        Assert.NotNull(result.PublishedAt);
    }

    [Fact]
    public async Task CreateAsync_leaves_PublishedAt_null_for_a_Draft()
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(ValidCreateRequest(status: BlogPostStatus.Draft));

        Assert.Null(result.PublishedAt);
    }

    [Fact]
    public async Task UpdateAsync_sets_PublishedAt_the_first_time_a_post_moves_to_Published()
    {
        var h = CreateHarness();
        var post = await h.Service.CreateAsync(ValidCreateRequest(status: BlogPostStatus.Draft));

        var updated = await h.Service.UpdateAsync(post.Id, new UpdateBlogPostRequestDto(
            "My First Post!", post.Slug, "Hello world.", BlogPostStatus.Published, null));

        Assert.NotNull(updated.PublishedAt);
    }

    [Fact]
    public async Task UpdateAsync_does_not_reset_PublishedAt_on_a_later_edit()
    {
        var h = CreateHarness();
        var post = await h.Service.CreateAsync(ValidCreateRequest(status: BlogPostStatus.Published));
        var originalPublishedAt = post.PublishedAt;

        var updated = await h.Service.UpdateAsync(post.Id, new UpdateBlogPostRequestDto(
            "Updated Title", post.Slug, "Updated content.", BlogPostStatus.Published, null));

        Assert.Equal(originalPublishedAt, updated.PublishedAt);
    }

    [Fact]
    public async Task CreateAsync_resolves_tags_creating_new_ones_and_reusing_existing_ones()
    {
        var h = CreateHarness();
        await h.Service.CreateAsync(ValidCreateRequest(slug: "post-a", tags: ["dotnet"]));

        var second = await h.Service.CreateAsync(ValidCreateRequest(slug: "post-b", tags: ["dotnet", "react"]));

        Assert.Equal(2, second.Tags.Count);
        Assert.Contains("dotnet", second.Tags);
        Assert.Contains("react", second.Tags);
        var tags = await h.TagRepository.GetAllAsync();
        Assert.Equal(2, tags.Count); // "dotnet" reused, not duplicated
    }

    [Fact]
    public async Task GetAllAsync_returns_posts_of_every_status_for_the_admin_view()
    {
        var h = CreateHarness();
        await h.Service.CreateAsync(ValidCreateRequest(slug: "draft-post", status: BlogPostStatus.Draft));
        await h.Service.CreateAsync(ValidCreateRequest(slug: "published-post", status: BlogPostStatus.Published));

        var posts = await h.Service.GetAllAsync();

        Assert.Equal(2, posts.Count);
    }

    [Fact]
    public async Task DeleteAsync_removes_the_post()
    {
        var h = CreateHarness();
        var post = await h.Service.CreateAsync(ValidCreateRequest());

        await h.Service.DeleteAsync(post.Id);

        await Assert.ThrowsAsync<BlogPostNotFoundException>(() => h.Service.GetByIdAsync(post.Id));
    }
}
