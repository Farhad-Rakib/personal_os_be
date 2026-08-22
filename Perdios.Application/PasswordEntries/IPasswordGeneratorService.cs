using Perdios.Application.PasswordEntries.Dtos;

namespace Perdios.Application.PasswordEntries;

/// <summary>
/// Pure, stateless password generation — no entity read/write, no vault
/// gate needed. Callers that need one call <see cref="Generate"/>
/// directly; it never touches storage or the vault.
/// </summary>
public interface IPasswordGeneratorService
{
    string Generate(GeneratePasswordRequestDto request);
}
