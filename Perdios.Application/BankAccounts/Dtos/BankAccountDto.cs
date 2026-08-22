namespace Perdios.Application.BankAccounts.Dtos;

public sealed record BankAccountDto(
    long Id,
    string BankName,
    string AccountName,
    string AccountNumberLast4,
    string AccountType,
    string? BranchName,
    string Currency,
    decimal CurrentBalance,
    string? Notes);
