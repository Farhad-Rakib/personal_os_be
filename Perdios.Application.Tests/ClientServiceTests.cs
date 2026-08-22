using Perdios.Application.Clients;
using Perdios.Application.Clients.Dtos;
using Perdios.Application.Common.Exceptions;
using Perdios.Application.Tests.TestDoubles;

namespace Perdios.Application.Tests;

public class ClientServiceTests
{
    private const long UserId = 1;
    private const long OtherUserId = 2;

    private sealed record Harness(ClientService Service, FakeClientRepository Repository, FakeUnitOfWork UnitOfWork);

    private static Harness CreateHarness()
    {
        var repository = new FakeClientRepository();
        var unitOfWork = new FakeUnitOfWork();
        return new Harness(new ClientService(repository, unitOfWork), repository, unitOfWork);
    }

    [Fact]
    public async Task CreateAsync_creates_a_client()
    {
        var h = CreateHarness();

        var result = await h.Service.CreateAsync(UserId, new CreateClientRequestDto("Acme Corp", "hello@acme.test", null, null));

        Assert.Equal("Acme Corp", result.Name);
    }

    [Fact]
    public async Task GetAllAsync_only_returns_the_requesting_users_clients()
    {
        var h = CreateHarness();
        await h.Service.CreateAsync(UserId, new CreateClientRequestDto("Acme Corp", null, null, null));
        await h.Service.CreateAsync(OtherUserId, new CreateClientRequestDto("Other Corp", null, null, null));

        var clients = await h.Service.GetAllAsync(UserId);

        Assert.Single(clients);
    }

    [Fact]
    public async Task DeleteAsync_removes_a_client_that_is_not_in_use()
    {
        var h = CreateHarness();
        var client = await h.Service.CreateAsync(UserId, new CreateClientRequestDto("Acme Corp", null, null, null));

        await h.Service.DeleteAsync(UserId, client.Id);

        Assert.Empty(await h.Service.GetAllAsync(UserId));
    }

    [Fact]
    public async Task DeleteAsync_throws_when_the_client_has_projects_or_invoices()
    {
        var h = CreateHarness();
        var client = await h.Service.CreateAsync(UserId, new CreateClientRequestDto("Acme Corp", null, null, null));
        h.Repository.InUseClientIds.Add(client.Id);

        await Assert.ThrowsAsync<ClientInUseException>(() => h.Service.DeleteAsync(UserId, client.Id));
        Assert.Single(await h.Service.GetAllAsync(UserId));
    }
}
