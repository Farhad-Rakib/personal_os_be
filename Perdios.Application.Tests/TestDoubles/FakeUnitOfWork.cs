using Perdios.Application.Common.Interfaces;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakeUnitOfWork : IUnitOfWork
{
    public bool TransactionBegun { get; private set; }
    public bool TransactionCommitted { get; private set; }
    public bool TransactionRolledBack { get; private set; }
    public int SaveChangesCallCount { get; private set; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SaveChangesCallCount++;
        return Task.FromResult(1);
    }

    public Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        TransactionBegun = true;
        return Task.CompletedTask;
    }

    public Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        TransactionCommitted = true;
        return Task.CompletedTask;
    }

    public Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        TransactionRolledBack = true;
        return Task.CompletedTask;
    }
}
