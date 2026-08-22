namespace Perdios.Application.Common.Interfaces;

/// <summary>
/// Implemented by any repository that stores vault-encrypted fields
/// (e.g. bank account numbers, card numbers/PINs, passwords). Registered
/// implementations are discovered by <c>IVaultService.ChangePinAsync</c>
/// so a PIN change re-encrypts every module's data without this
/// interface's owner (task-group-01) needing to know those modules exist
/// yet.
/// </summary>
/// <remarks>
/// Implementations must only mark entities modified (e.g. via the
/// module's repository <c>Update</c> call) and must NOT call
/// <see cref="IUnitOfWork.SaveChangesAsync"/> themselves — the caller
/// commits every rotatable's changes together with the vault settings
/// update in one transaction.
/// </remarks>
public interface IVaultRotatable
{
    Task ReencryptAllAsync(long userId, byte[] oldKey, byte[] newKey, CancellationToken cancellationToken = default);
}
