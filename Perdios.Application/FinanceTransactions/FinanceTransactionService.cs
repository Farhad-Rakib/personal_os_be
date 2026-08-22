using Perdios.Application.Common.Exceptions;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.FinanceTransactions.Dtos;
using Perdios.Domain.Entities;

namespace Perdios.Application.FinanceTransactions;

public sealed class FinanceTransactionService : IFinanceTransactionService
{
    private readonly IFinanceTransactionRepository _financeTransactionRepository;
    private readonly IFinanceCategoryRepository _financeCategoryRepository;
    private readonly IBankAccountRepository _bankAccountRepository;
    private readonly IUnitOfWork _unitOfWork;

    public FinanceTransactionService(
        IFinanceTransactionRepository financeTransactionRepository,
        IFinanceCategoryRepository financeCategoryRepository,
        IBankAccountRepository bankAccountRepository,
        IUnitOfWork unitOfWork)
    {
        _financeTransactionRepository = financeTransactionRepository;
        _financeCategoryRepository = financeCategoryRepository;
        _bankAccountRepository = bankAccountRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<FinanceTransactionDto>> GetAllAsync(
        long userId, DateTime? from, DateTime? to, long? categoryId, string? type, CancellationToken cancellationToken = default)
    {
        var transactions = await _financeTransactionRepository.GetAllByUserIdAsync(userId, from, to, categoryId, type, cancellationToken);
        return transactions.Select(t => ToDto(t)).ToList();
    }

    public async Task<FinanceTransactionDto> CreateAsync(long userId, CreateFinanceTransactionRequestDto request, CancellationToken cancellationToken = default)
    {
        var category = await _financeCategoryRepository.GetByIdForUserAsync(request.FinanceCategoryId, userId, cancellationToken)
            ?? throw new FinanceCategoryNotFoundException();

        await EnsureBankAccountOwnedAsync(userId, request.BankAccountId, cancellationToken);

        var transaction = new FinanceTransaction
        {
            UserId = userId,
            Date = request.Date,
            Amount = request.Amount,
            Type = request.Type,
            FinanceCategoryId = request.FinanceCategoryId,
            BankAccountId = request.BankAccountId,
            Description = request.Description
        };

        await _financeTransactionRepository.AddAsync(transaction, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(transaction, category);
    }

    public async Task<FinanceTransactionDto> UpdateAsync(long userId, long id, UpdateFinanceTransactionRequestDto request, CancellationToken cancellationToken = default)
    {
        var transaction = await _financeTransactionRepository.GetByIdForUserAsync(id, userId, cancellationToken)
            ?? throw new FinanceTransactionNotFoundException();

        var category = await _financeCategoryRepository.GetByIdForUserAsync(request.FinanceCategoryId, userId, cancellationToken)
            ?? throw new FinanceCategoryNotFoundException();

        await EnsureBankAccountOwnedAsync(userId, request.BankAccountId, cancellationToken);

        transaction.Date = request.Date;
        transaction.Amount = request.Amount;
        transaction.Type = request.Type;
        transaction.FinanceCategoryId = request.FinanceCategoryId;
        transaction.BankAccountId = request.BankAccountId;
        transaction.Description = request.Description;

        _financeTransactionRepository.Update(transaction);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(transaction, category);
    }

    public async Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var transaction = await _financeTransactionRepository.GetByIdForUserAsync(id, userId, cancellationToken)
            ?? throw new FinanceTransactionNotFoundException();

        _financeTransactionRepository.Delete(transaction);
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

    private static FinanceTransactionDto ToDto(FinanceTransaction transaction, FinanceCategory? category = null) => new(
        transaction.Id,
        transaction.Date,
        transaction.Amount,
        transaction.Type,
        transaction.FinanceCategoryId,
        (category ?? transaction.FinanceCategory)?.Name ?? string.Empty,
        transaction.BankAccountId,
        transaction.Description,
        transaction.RecurringTemplateId);
}
