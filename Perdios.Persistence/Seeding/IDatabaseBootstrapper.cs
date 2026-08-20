namespace Perdios.Persistence.Seeding;

public interface IDatabaseBootstrapper
{
    Task InitializeAsync(CancellationToken cancellationToken = default);
}
