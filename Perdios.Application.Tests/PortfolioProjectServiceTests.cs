using Perdios.Application.Common.Exceptions;
using Perdios.Application.PortfolioProjects;
using Perdios.Application.PortfolioProjects.Dtos;
using Perdios.Application.Public.Dtos;
using Perdios.Application.Tests.TestDoubles;

namespace Perdios.Application.Tests;

public class PortfolioProjectServiceTests
{
    private sealed record Harness(PortfolioProjectService Service, FakePortfolioProjectRepository Repository, FakeUnitOfWork UnitOfWork);

    private static Harness CreateHarness()
    {
        var repository = new FakePortfolioProjectRepository();
        var unitOfWork = new FakeUnitOfWork();
        return new Harness(new PortfolioProjectService(repository, unitOfWork), repository, unitOfWork);
    }

    [Fact]
    public async Task CreateAsync_stores_and_returns_TechTags_as_a_list()
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(new CreatePortfolioProjectRequestDto(
            "Perdios", "A personal digital OS", "https://example.com", null, null, false, ["C#", "React", "Postgres"], 1));

        Assert.Equal(3, result.TechTags.Count);
        Assert.Contains("React", result.TechTags);
    }

    [Fact]
    public async Task GetAllAsync_orders_by_DisplayOrder()
    {
        var h = CreateHarness();
        await h.Service.CreateAsync(new CreatePortfolioProjectRequestDto("Second", null, null, null, null, false, null, 2));
        await h.Service.CreateAsync(new CreatePortfolioProjectRequestDto("First", null, null, null, null, false, null, 1));

        var projects = await h.Service.GetAllAsync();

        Assert.Equal("First", projects[0].Title);
        Assert.Equal("Second", projects[1].Title);
    }

    [Fact]
    public async Task DeleteAsync_throws_NotFound_for_a_missing_project()
    {
        var h = CreateHarness();

        await Assert.ThrowsAsync<PortfolioProjectNotFoundException>(() => h.Service.DeleteAsync(999));
    }

    [Fact]
    public void PublicPortfolioProjectDto_does_not_expose_the_internal_DisplayOrder_field()
    {
        var publicDtoProperties = typeof(PublicPortfolioProjectDto).GetProperties().Select(p => p.Name);
        Assert.DoesNotContain("DisplayOrder", publicDtoProperties);
    }
}
