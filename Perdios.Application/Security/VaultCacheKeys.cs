namespace Perdios.Application.Security;

public static class VaultCacheKeys
{
    public static string UnlockedKey(long userId) => $"vault:key:{userId}";
}
