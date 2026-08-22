using Perdios.Application.Common.Exceptions;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.Contact.Dtos;
using Perdios.Domain.Entities;

namespace Perdios.Application.Contact;

public sealed class ContactMessageService : IContactMessageService
{
    private readonly IContactMessageRepository _contactMessageRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ContactMessageService(IContactMessageRepository contactMessageRepository, IUnitOfWork unitOfWork)
    {
        _contactMessageRepository = contactMessageRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<ContactMessageDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var messages = await _contactMessageRepository.GetAllOrderedAsync(cancellationToken);
        return messages.Select(ToDto).ToList();
    }

    public async Task<ContactMessageDto> MarkAsReadAsync(long id, CancellationToken cancellationToken = default)
    {
        var message = await GetOwnedAsync(id, cancellationToken);
        message.IsRead = true;
        _contactMessageRepository.Update(message);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDto(message);
    }

    public async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var message = await GetOwnedAsync(id, cancellationToken);
        _contactMessageRepository.Delete(message);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<ContactMessage> GetOwnedAsync(long id, CancellationToken cancellationToken)
    {
        return await _contactMessageRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new ContactMessageNotFoundException();
    }

    private static ContactMessageDto ToDto(ContactMessage message) => new(
        message.Id,
        message.Name,
        message.Email,
        message.Message,
        message.IsRead,
        message.CreatedAt);
}
