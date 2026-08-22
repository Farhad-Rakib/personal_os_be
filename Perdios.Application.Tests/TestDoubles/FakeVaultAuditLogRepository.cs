using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakeVaultAuditLogRepository : IVaultAuditLogRepository
{
    public List<VaultAuditLog> Added { get; } = new();

    public Task<VaultAuditLog> AddAsync(VaultAuditLog entity, CancellationToken cancellationToken = default)
    {
        Added.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<VaultAuditLog?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult<VaultAuditLog?>(Added.FirstOrDefault(x => x.Id == id));
    }

    public Task<IReadOnlyList<VaultAuditLog>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult((IReadOnlyList<VaultAuditLog>)Added.ToList());
    }

    public void Update(VaultAuditLog entity)
    {
    }

    public void Delete(VaultAuditLog entity)
    {
        Added.Remove(entity);
    }
}
