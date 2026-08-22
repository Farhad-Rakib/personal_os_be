using Perdios.Application.Contact.Dtos;

namespace Perdios.Application.Contact;

public interface IContactMessageService
{
    Task<IReadOnlyList<ContactMessageDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ContactMessageDto> MarkAsReadAsync(long id, CancellationToken cancellationToken = default);
    Task DeleteAsync(long id, CancellationToken cancellationToken = default);
}
