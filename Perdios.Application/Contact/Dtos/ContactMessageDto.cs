namespace Perdios.Application.Contact.Dtos;

public sealed record ContactMessageDto(
    long Id,
    string Name,
    string Email,
    string Message,
    bool IsRead,
    DateTime CreatedAt);
