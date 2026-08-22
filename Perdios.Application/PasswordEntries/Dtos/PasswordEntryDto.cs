namespace Perdios.Application.PasswordEntries.Dtos;

public sealed record PasswordEntryDto(
    long Id,
    string SiteName,
    string? Url,
    string Username,
    string? Category,
    string? Notes,
    DateTime? LastChangedAt);
