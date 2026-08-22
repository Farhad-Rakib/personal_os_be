using Perdios.Application.Common.Exceptions;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.FinanceCategories.Dtos;
using Perdios.Domain.Entities;

namespace Perdios.Application.FinanceCategories;

public sealed class FinanceCategoryService : IFinanceCategoryService
{
    private readonly IFinanceCategoryRepository _financeCategoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public FinanceCategoryService(IFinanceCategoryRepository financeCategoryRepository, IUnitOfWork unitOfWork)
    {
        _financeCategoryRepository = financeCategoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<FinanceCategoryDto>> GetAllAsync(long userId, CancellationToken cancellationToken = default)
    {
        var categories = await _financeCategoryRepository.GetAllByUserIdAsync(userId, cancellationToken);
        return categories.Select(ToDto).ToList();
    }

    public async Task<FinanceCategoryDto> CreateAsync(long userId, CreateFinanceCategoryRequestDto request, CancellationToken cancellationToken = default)
    {
        var category = new FinanceCategory
        {
            UserId = userId,
            Name = request.Name,
            Type = request.Type
        };

        await _financeCategoryRepository.AddAsync(category, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(category);
    }

    public async Task<FinanceCategoryDto> UpdateAsync(long userId, long id, UpdateFinanceCategoryRequestDto request, CancellationToken cancellationToken = default)
    {
        var category = await _financeCategoryRepository.GetByIdForUserAsync(id, userId, cancellationToken)
            ?? throw new FinanceCategoryNotFoundException();

        category.Name = request.Name;
        category.Type = request.Type;

        _financeCategoryRepository.Update(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(category);
    }

    public async Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var category = await _financeCategoryRepository.GetByIdForUserAsync(id, userId, cancellationToken)
            ?? throw new FinanceCategoryNotFoundException();

        if (await _financeCategoryRepository.IsInUseAsync(id, cancellationToken))
            throw new FinanceCategoryInUseException();

        _financeCategoryRepository.Delete(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static FinanceCategoryDto ToDto(FinanceCategory category) => new(category.Id, category.Name, category.Type);
}
