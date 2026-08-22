namespace Perdios.Application.PasswordEntries.Dtos;

/// <summary>
/// <see cref="Password"/> is optional: the list/detail DTOs never return
/// the password (per the task group's design), so an edit form can't
/// pre-fill it. Omitting it (null/empty) leaves the stored password
/// unchanged; a non-empty value re-encrypts it under the current vault
/// key and refreshes <c>LastChangedAt</c>.
/// </summary>
public sealed record UpdatePasswordEntryRequestDto(
    string SiteName,
    string? Url,
    string Username,
    string? Password,
    string? Category,
    string? Notes);
