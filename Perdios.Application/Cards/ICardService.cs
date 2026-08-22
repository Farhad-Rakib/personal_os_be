using Perdios.Application.Cards.Dtos;

namespace Perdios.Application.Cards;

public interface ICardService
{
    Task<IReadOnlyList<CardDto>> GetAllAsync(long userId, CancellationToken cancellationToken = default);
    Task<CardDto> GetByIdAsync(long userId, long id, CancellationToken cancellationToken = default);
    Task<CardDto> CreateAsync(long userId, CreateCardRequestDto request, CancellationToken cancellationToken = default);
    Task<CardDto> UpdateAsync(long userId, long id, UpdateCardRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default);
    Task<RevealCardFieldResponseDto> RevealAsync(long userId, long id, RevealCardFieldRequestDto request, CancellationToken cancellationToken = default);
}
