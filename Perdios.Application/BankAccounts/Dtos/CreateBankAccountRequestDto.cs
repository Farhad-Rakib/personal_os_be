namespace Perdios.Application.BankAccounts.Dtos;

public sealed record CreateBankAccountRequestDto(
    string BankName,
    string AccountName,
    string AccountNumber,
    string AccountType,
    string? BranchName,
    string Currency,
    decimal CurrentBalance,
    string? Notes);
