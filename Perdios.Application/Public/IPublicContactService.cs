using Perdios.Application.Contact.Dtos;

namespace Perdios.Application.Public;

public interface IPublicContactService
{
    Task SubmitAsync(SubmitContactMessageRequestDto request, CancellationToken cancellationToken = default);
}
