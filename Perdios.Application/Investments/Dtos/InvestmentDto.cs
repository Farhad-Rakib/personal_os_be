namespace Perdios.Application.Investments.Dtos;

public sealed record InvestmentDto(
    long Id,
    string Type,
    string InstitutionName,
    string? AccountOrCertificateNumber,
    decimal? PrincipalAmount,
    decimal? InterestRate,
    decimal? MaturityValue,
    DateTime PurchaseDate,
    DateTime? MaturityDate,
    decimal? Quantity,
    decimal? CurrentUnitPrice,
    string? Notes,
    decimal CurrentValue);
