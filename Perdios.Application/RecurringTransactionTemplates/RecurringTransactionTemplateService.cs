using Perdios.Application.Common.Exceptions;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.RecurringTransactionTemplates.Dtos;
using Perdios.Domain.Entities;

namespace Perdios.Application.RecurringTransactionTemplates;

public sealed class RecurringTransactionTemplateService : IRecurringTransactionTemplateService
{
    private readonly IRecurringTransactionTemplateRepository _templateRepository;
    private readonly IFinanceCategoryRepository _financeCategoryRepository;
    private readonly IBankAccountRepository _bankAccountRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RecurringTransactionTemplateService(
        IRecurringTransactionTemplateRepository templateRepository,
        IFinanceCategoryRepository financeCategoryRepository,
        IBankAccountRepository bankAccountRepository,
        IUnitOfWork unitOfWork)
    {
        _templateRepository = templateRepository;
        _financeCategoryRepository = financeCategoryRepository;
        _bankAccountRepository = bankAccountRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<RecurringTransactionTemplateDto>> GetAllAsync(long userId, CancellationToken cancellationToken = default)
    {
        var templates = await _templateRepository.GetAllByUserIdAsync(userId, cancellationToken);
        return templates.Select(t => ToDto(t)).ToList();
    }

    public async Task<RecurringTransactionTemplateDto> CreateAsync(long userId, CreateRecurringTransactionTemplateRequestDto request, CancellationToken cancellationToken = default)
    {
        var category = await _financeCategoryRepository.GetByIdForUserAsync(request.FinanceCategoryId, userId, cancellationToken)
            ?? throw new FinanceCategoryNotFoundException();

        await EnsureBankAccountOwnedAsync(userId, request.BankAccountId, cancellationToken);

        var template = new RecurringTransactionTemplate
        {
            UserId = userId,
            FinanceCategoryId = request.FinanceCategoryId,
            BankAccountId = request.BankAccountId,
            Amount = request.Amount,
            Type = request.Type,
            Description = request.Description,
            Frequency = request.Frequency,
            NextDueDate = request.NextDueDate,
            IsActive = request.IsActive
        };

        await _templateRepository.AddAsync(template, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(template, category);
    }

    public async Task<RecurringTransactionTemplateDto> UpdateAsync(long userId, long id, UpdateRecurringTransactionTemplateRequestDto request, CancellationToken cancellationToken = default)
    {
        var template = await _templateRepository.GetByIdForUserAsync(id, userId, cancellationToken)
            ?? throw new RecurringTransactionTemplateNotFoundException();

        var category = await _financeCategoryRepository.GetByIdForUserAsync(request.FinanceCategoryId, userId, cancellationToken)
            ?? throw new FinanceCategoryNotFoundException();

        await EnsureBankAccountOwnedAsync(userId, request.BankAccountId, cancellationToken);

        template.FinanceCategoryId = request.FinanceCategoryId;
        template.BankAccountId = request.BankAccountId;
        template.Amount = request.Amount;
        template.Type = request.Type;
        template.Description = request.Description;
        template.Frequency = request.Frequency;
        template.NextDueDate = request.NextDueDate;
        template.IsActive = request.IsActive;

        _templateRepository.Update(template);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(template, category);
    }

    public async Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var template = await _templateRepository.GetByIdForUserAsync(id, userId, cancellationToken)
            ?? throw new RecurringTransactionTemplateNotFoundException();

        _templateRepository.Delete(template);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureBankAccountOwnedAsync(long userId, long? bankAccountId, CancellationToken cancellationToken)
    {
        if (!bankAccountId.HasValue)
            return;

        var account = await _bankAccountRepository.GetByIdForUserAsync(bankAccountId.Value, userId, cancellationToken);
        if (account is null)
            throw new BankAccountNotFoundException();
    }

    private static RecurringTransactionTemplateDto ToDto(RecurringTransactionTemplate template, FinanceCategory? category = null) => new(
        template.Id,
        template.FinanceCategoryId,
        (category ?? template.FinanceCategory)?.Name ?? string.Empty,
        template.BankAccountId,
        template.Amount,
        template.Type,
        template.Description,
        template.Frequency,
        template.NextDueDate,
        template.IsActive);
}
