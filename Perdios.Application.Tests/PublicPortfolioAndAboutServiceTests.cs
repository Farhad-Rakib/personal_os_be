using Perdios.Application.AboutPage;
using Perdios.Application.AboutPage.Dtos;
using Perdios.Application.PortfolioProjects;
using Perdios.Application.PortfolioProjects.Dtos;
using Perdios.Application.Public;
using Perdios.Application.Tests.TestDoubles;

namespace Perdios.Application.Tests;

public class PublicPortfolioServiceTests
{
    [Fact]
    public async Task GetAllAsync_returns_the_same_projects_the_admin_service_created_ordered_by_DisplayOrder()
    {
        var repository = new FakePortfolioProjectRepository();
        var adminService = new PortfolioProjectService(repository, new FakeUnitOfWork());
        await adminService.CreateAsync(new CreatePortfolioProjectRequestDto("Second", null, null, null, null, false, null, 2));
        await adminService.CreateAsync(new CreatePortfolioProjectRequestDto("First", "Desc", "https://example.com", null, null, false, ["C#"], 1));

        var publicService = new PublicPortfolioService(repository);
        var projects = await publicService.GetAllAsync();

        Assert.Equal("First", projects[0].Title);
        Assert.Contains("C#", projects[0].TechTags);
        Assert.Equal("Second", projects[1].Title);
    }
}

public class AboutPageServiceTests
{
    [Fact]
    public async Task GetAsync_returns_empty_content_when_never_set()
    {
        var repository = new FakeAboutPageContentRepository();
        var service = new AboutPageService(repository, new FakeUnitOfWork());

        var result = await service.GetAsync();

        Assert.Equal(string.Empty, result.Content);
    }

    [Fact]
    public async Task UpdateAsync_creates_the_single_row_on_first_call_and_updates_it_afterward()
    {
        var repository = new FakeAboutPageContentRepository();
        var service = new AboutPageService(repository, new FakeUnitOfWork());

        await service.UpdateAsync(new UpdateAboutPageRequestDto("First version."));
        var updated = await service.UpdateAsync(new UpdateAboutPageRequestDto("Second version."));

        Assert.Equal("Second version.", updated.Content);
        var all = await repository.GetAllAsync();
        Assert.Single(all); // still exactly one row, not two
    }
}

public class PublicAboutServiceTests
{
    [Fact]
    public async Task GetAsync_reflects_content_set_via_the_admin_service()
    {
        var repository = new FakeAboutPageContentRepository();
        var adminService = new AboutPageService(repository, new FakeUnitOfWork());
        await adminService.UpdateAsync(new UpdateAboutPageRequestDto("I build personal software."));

        var publicService = new PublicAboutService(repository);
        var result = await publicService.GetAsync();

        Assert.Equal("I build personal software.", result.Content);
    }
}
