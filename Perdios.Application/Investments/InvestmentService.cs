using Perdios.Application.Common.Exceptions;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.Investments.Dtos;
using Perdios.Domain.Entities;
using Perdios.Domain.Enums;

namespace Perdios.Application.Investments;

public sealed class InvestmentService : IInvestmentService
{
    private readonly IInvestmentRepository _investmentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public InvestmentService(IInvestmentRepository investmentRepository, IUnitOfWork unitOfWork)
    {
        _investmentRepository = investmentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<InvestmentDto>> GetAllAsync(long userId, string? type, CancellationToken cancellationToken = default)
    {
        var investments = await _investmentRepository.GetAllByUserIdAsync(userId, type, cancellationToken);
        return investments.Select(i => ToDto(i)).ToList();
    }

    public async Task<InvestmentDto> GetByIdAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var investment = await GetOwnedAsync(userId, id, cancellationToken);
        return ToDto(investment);
    }

    public async Task<InvestmentDto> CreateAsync(long userId, CreateInvestmentRequestDto request, CancellationToken cancellationToken = default)
    {
        var investment = new Investment
        {
            UserId = userId,
            Type = request.Type,
            InstitutionName = request.InstitutionName,
            AccountOrCertificateNumber = request.AccountOrCertificateNumber,
            PrincipalAmount = request.PrincipalAmount,
            InterestRate = request.InterestRate,
            MaturityValue = request.MaturityValue,
            PurchaseDate = request.PurchaseDate,
            MaturityDate = request.MaturityDate,
            Quantity = request.Quantity,
            CurrentUnitPrice = request.CurrentUnitPrice,
            Notes = request.Notes
        };

        await _investmentRepository.AddAsync(investment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(investment);
    }

    public async Task<InvestmentDto> UpdateAsync(long userId, long id, UpdateInvestmentRequestDto request, CancellationToken cancellationToken = default)
    {
        var investment = await GetOwnedAsync(userId, id, cancellationToken);

        investment.Type = request.Type;
        investment.InstitutionName = request.InstitutionName;
        investment.AccountOrCertificateNumber = request.AccountOrCertificateNumber;
        investment.PrincipalAmount = request.PrincipalAmount;
        investment.InterestRate = request.InterestRate;
        investment.MaturityValue = request.MaturityValue;
        investment.PurchaseDate = request.PurchaseDate;
        investment.MaturityDate = request.MaturityDate;
        investment.Quantity = request.Quantity;
        investment.CurrentUnitPrice = request.CurrentUnitPrice;
        investment.Notes = request.Notes;

        _investmentRepository.Update(investment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(investment);
    }

    public async Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var investment = await GetOwnedAsync(userId, id, cancellationToken);

        _investmentRepository.Delete(investment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<InvestmentDto> UpdateCurrentPriceAsync(long userId, long id, UpdateCurrentPriceRequestDto request, CancellationToken cancellationToken = default)
    {
        var investment = await GetOwnedAsync(userId, id, cancellationToken);

        if (investment.Type != InvestmentType.Security)
            throw new InvalidInvestmentOperationException("Only Security investments support a current price update.");

        investment.CurrentUnitPrice = request.CurrentUnitPrice;

        _investmentRepository.Update(investment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(investment);
    }

    public async Task<PortfolioSummaryDto> GetPortfolioSummaryAsync(long userId, CancellationToken cancellationToken = default)
    {
        var investments = await _investmentRepository.GetAllByUserIdAsync(userId, null, cancellationToken);
        var now = DateTime.UtcNow;

        var rows = investments.Select(i => (
            i.Type,
            Invested: i.PrincipalAmount ?? InvestmentValueCalculator.Calculate(i, now),
            CurrentValue: InvestmentValueCalculator.Calculate(i, now)
        )).ToList();

        var byType = rows
            .GroupBy(r => r.Type)
            .Select(g => new TypeSummaryDto(g.Key, g.Sum(r => r.Invested), g.Sum(r => r.CurrentValue)))
            .OrderBy(t => t.Type)
            .ToList();

        return new PortfolioSummaryDto(rows.Sum(r => r.Invested), rows.Sum(r => r.CurrentValue), byType);
    }

    private async Task<Investment> GetOwnedAsync(long userId, long id, CancellationToken cancellationToken)
    {
        return await _investmentRepository.GetByIdForUserAsync(id, userId, cancellationToken)
            ?? throw new InvestmentNotFoundException();
    }

    private static InvestmentDto ToDto(Investment investment, DateTime? asOfUtc = null) => new(
        investment.Id,
        investment.Type,
        investment.InstitutionName,
        investment.AccountOrCertificateNumber,
        investment.PrincipalAmount,
        investment.InterestRate,
        investment.MaturityValue,
        investment.PurchaseDate,
        investment.MaturityDate,
        investment.Quantity,
        investment.CurrentUnitPrice,
        investment.Notes,
        InvestmentValueCalculator.Calculate(investment, asOfUtc ?? DateTime.UtcNow));
}
