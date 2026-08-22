namespace Perdios.Application.BankAccounts.Dtos;

public sealed record UpdateBankAccountRequestDto(
    string BankName,
    string AccountName,
    string AccountType,
    string? BranchName,
    string Currency,
    string? Notes);
