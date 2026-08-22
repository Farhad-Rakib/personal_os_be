namespace Perdios.Application.BankAccounts.Dtos;

public sealed record UpdateBalanceRequestDto(decimal NewBalance, string? Note);
