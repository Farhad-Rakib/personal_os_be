using Perdios.Application.Common.Exceptions;
using Perdios.Application.Projects;
using Perdios.Application.Projects.Dtos;
using Perdios.Application.Tests.TestDoubles;
using Perdios.Domain.Entities;
using Perdios.Domain.Enums;

namespace Perdios.Application.Tests;

public class ProjectServiceTests
{
    private const long UserId = 1;
    private const long OtherUserId = 2;

    private sealed record Harness(ProjectService Service, FakeProjectRepository Repository, FakeClientRepository ClientRepository, FakeUnitOfWork UnitOfWork);

    private static Harness CreateHarness()
    {
        var repository = new FakeProjectRepository();
        var clientRepository = new FakeClientRepository();
        var unitOfWork = new FakeUnitOfWork();
        return new Harness(new ProjectService(repository, clientRepository, unitOfWork), repository, clientRepository, unitOfWork);
    }

    private static async Task<long> CreateClientId(Harness h, long userId = UserId)
    {
        var client = await h.ClientRepository.AddAsync(new Client { UserId = userId, Name = "Acme Corp" });
        return client.Id;
    }

    [Fact]
    public async Task CreateAsync_creates_a_project_for_an_owned_client()
    {
        var h = CreateHarness();
        var clientId = await CreateClientId(h);

        var result = await h.Service.CreateAsync(UserId, new CreateProjectRequestDto(clientId, "Website Redesign", null, ProjectRateType.Hourly, 75m, ProjectStatus.Active));

        Assert.Equal("Website Redesign", result.Title);
        Assert.Equal("Acme Corp", result.ClientName);
    }

    [Fact]
    public async Task CreateAsync_throws_when_the_client_belongs_to_another_user()
    {
        var h = CreateHarness();
        var clientId = await CreateClientId(h, userId: OtherUserId);

        await Assert.ThrowsAsync<ClientNotFoundException>(() => h.Service.CreateAsync(
            UserId, new CreateProjectRequestDto(clientId, "Website Redesign", null, ProjectRateType.Hourly, 75m, ProjectStatus.Active)));
    }

    [Fact]
    public async Task DeleteAsync_throws_NotFound_for_another_users_project()
    {
        var h = CreateHarness();
        var clientId = await CreateClientId(h);
        var project = await h.Service.CreateAsync(UserId, new CreateProjectRequestDto(clientId, "Website Redesign", null, ProjectRateType.Fixed, 5000m, ProjectStatus.Active));

        await Assert.ThrowsAsync<ProjectNotFoundException>(() => h.Service.DeleteAsync(OtherUserId, project.Id));
    }
}
