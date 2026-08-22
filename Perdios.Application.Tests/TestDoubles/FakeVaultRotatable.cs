using Perdios.Application.Common.Interfaces;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakeVaultRotatable : IVaultRotatable
{
    public int CallCount { get; private set; }
    public byte[]? LastOldKey { get; private set; }
    public byte[]? LastNewKey { get; private set; }

    public Task ReencryptAllAsync(long userId, byte[] oldKey, byte[] newKey, CancellationToken cancellationToken = default)
    {
        CallCount++;
        LastOldKey = oldKey;
        LastNewKey = newKey;
        return Task.CompletedTask;
    }
}
