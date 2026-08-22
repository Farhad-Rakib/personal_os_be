using Perdios.Application.BankAccounts.Dtos;
using Perdios.Application.Common.Exceptions;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.Security;
using Perdios.Domain.Entities;

namespace Perdios.Application.BankAccounts;

public sealed class BankAccountService : IBankAccountService
{
    private readonly IBankAccountRepository _bankAccountRepository;
    private readonly IBankAccountBalanceHistoryRepository _balanceHistoryRepository;
    private readonly IVaultEncryptionService _vaultEncryptionService;
    private readonly IUnitOfWork _unitOfWork;

    public BankAccountService(
        IBankAccountRepository bankAccountRepository,
        IBankAccountBalanceHistoryRepository balanceHistoryRepository,
        IVaultEncryptionService vaultEncryptionService,
        IUnitOfWork unitOfWork)
    {
        _bankAccountRepository = bankAccountRepository;
        _balanceHistoryRepository = balanceHistoryRepository;
        _vaultEncryptionService = vaultEncryptionService;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<BankAccountDto>> GetAllAsync(long userId, CancellationToken cancellationToken = default)
    {
        var accounts = await _bankAccountRepository.GetAllByUserIdAsync(userId, cancellationToken);
        return accounts.Select(ToDto).ToList();
    }

    public async Task<BankAccountDto> GetByIdAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var account = await GetOwnedAsync(userId, id, cancellationToken);
        return ToDto(account);
    }

    public async Task<BankAccountDto> CreateAsync(long userId, CreateBankAccountRequestDto request, CancellationToken cancellationToken = default)
    {
        var encrypted = await _vaultEncryptionService.EncryptAsync(userId, request.AccountNumber, cancellationToken);

        var account = new BankAccount
        {
            UserId = userId,
            BankName = request.BankName,
            AccountName = request.AccountName,
            AccountNumberEncrypted = encrypted,
            AccountNumberLast4 = Last4(request.AccountNumber),
            AccountType = request.AccountType,
            BranchName = request.BranchName,
            Currency = request.Currency,
            CurrentBalance = request.CurrentBalance,
            Notes = request.Notes
        };

        await _bankAccountRepository.AddAsync(account, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(account);
    }

    public async Task<BankAccountDto> UpdateAsync(long userId, long id, UpdateBankAccountRequestDto request, CancellationToken cancellationToken = default)
    {
        var account = await GetOwnedAsync(userId, id, cancellationToken);

        account.BankName = request.BankName;
        account.AccountName = request.AccountName;
        account.AccountType = request.AccountType;
        account.BranchName = request.BranchName;
        account.Currency = request.Currency;
        account.Notes = request.Notes;

        _bankAccountRepository.Update(account);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(account);
    }

    public async Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var account = await GetOwnedAsync(userId, id, cancellationToken);

        _bankAccountRepository.Delete(account);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<BankAccountDto> UpdateBalanceAsync(long userId, long id, UpdateBalanceRequestDto request, CancellationToken cancellationToken = default)
    {
        var account = await GetOwnedAsync(userId, id, cancellationToken);

        var history = new BankAccountBalanceHistory
        {
            BankAccountId = account.Id,
            PreviousBalance = account.CurrentBalance,
            NewBalance = request.NewBalance,
            Note = request.Note
        };

        account.CurrentBalance = request.NewBalance;

        _bankAccountRepository.Update(account);
        await _balanceHistoryRepository.AddAsync(history, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(account);
    }

    public async Task<IReadOnlyList<BalanceHistoryDto>> GetBalanceHistoryAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        await GetOwnedAsync(userId, id, cancellationToken);

        var history = await _balanceHistoryRepository.GetByBankAccountIdAsync(id, cancellationToken);
        return history.Select(h => new BalanceHistoryDto(h.Id, h.PreviousBalance, h.NewBalance, h.Note, h.CreatedAt)).ToList();
    }

    public async Task<RevealAccountNumberResponseDto> RevealAccountNumberAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var account = await GetOwnedAsync(userId, id, cancellationToken);

        var plaintext = await _vaultEncryptionService.DecryptAsync(
            userId, account.AccountNumberEncrypted, nameof(BankAccount), account.Id, cancellationToken);

        return new RevealAccountNumberResponseDto(plaintext);
    }

    private async Task<BankAccount> GetOwnedAsync(long userId, long id, CancellationToken cancellationToken)
    {
        return await _bankAccountRepository.GetByIdForUserAsync(id, userId, cancellationToken)
            ?? throw new BankAccountNotFoundException();
    }

    private static string Last4(string accountNumber) =>
        accountNumber.Length <= 4 ? accountNumber : accountNumber[^4..];

    private static BankAccountDto ToDto(BankAccount account) => new(
        account.Id,
        account.BankName,
        account.AccountName,
        account.AccountNumberLast4,
        account.AccountType,
        account.BranchName,
        account.Currency,
        account.CurrentBalance,
        account.Notes);
}
