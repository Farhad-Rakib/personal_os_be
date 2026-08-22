namespace Perdios.Application.Common.Configuration;

public sealed class VaultOptions
{
    public const string SectionName = "Vault";

    public int AutoLockMinutes { get; set; } = 10;
    public int DefaultPbkdf2Iterations { get; set; } = 210_000;
}
