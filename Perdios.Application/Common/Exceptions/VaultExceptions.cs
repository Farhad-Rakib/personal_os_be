namespace Perdios.Application.Common.Exceptions;

public sealed class VaultLockedException : AppException
{
    public VaultLockedException()
        : base("Vault is locked.", 423)
    {
    }
}

public sealed class VaultNotSetUpException : AppException
{
    public VaultNotSetUpException()
        : base("Vault has not been set up yet.", 409)
    {
    }
}

public sealed class VaultAlreadySetUpException : AppException
{
    public VaultAlreadySetUpException()
        : base("Vault has already been set up.", 409)
    {
    }
}

public sealed class InvalidVaultPinException : AppException
{
    public InvalidVaultPinException()
        : base("Incorrect PIN.", 401)
    {
    }
}
