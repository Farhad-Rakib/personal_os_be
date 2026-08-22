namespace Perdios.Application.PasswordEntries.Dtos;

public sealed record CreatePasswordEntryRequestDto(
    string SiteName,
    string? Url,
    string Username,
    string Password,
    string? Category,
    string? Notes);
