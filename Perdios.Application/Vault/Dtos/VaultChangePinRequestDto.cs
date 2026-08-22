namespace Perdios.Application.Vault.Dtos;

public sealed record VaultChangePinRequestDto(string CurrentPin, string NewPin, string ConfirmNewPin);
