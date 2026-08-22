using Perdios.Application.Common.Interfaces;
using Perdios.Application.Investments;

namespace Perdios.Application.Dashboard;

/// <summary>
/// Sums bank account CurrentBalance + investment CurrentValue. Reuses
/// Group 06's InvestmentValueCalculator (the same estimate the
/// Investments portfolio summary uses) rather than a second, possibly
/// diverging notion of "current value" — see the QA checklist's
/// requirement that this figure match a manual sum at the moment of the
/// check. No liabilities modeled, per the task group's explicit note
/// that none exist in the PRD.
/// </summary>
public sealed class NetWorthService : INetWorthService
{
    private readonly IBankAccountRepository _bankAccountRepository;
    private readonly IInvestmentRepository _investmentRepository;

    public NetWorthService(IBankAccountRepository bankAccountRepository, IInvestmentRepository investmentRepository)
    {
        _bankAccountRepository = bankAccountRepository;
        _investmentRepository = investmentRepository;
    }

    public async Task<decimal> ComputeAsync(long userId, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        var bankAccounts = await _bankAccountRepository.GetAllByUserIdAsync(userId, cancellationToken);
        var bankTotal = bankAccounts.Sum(x => x.CurrentBalance);

        var investments = await _investmentRepository.GetAllByUserIdAsync(userId, null, cancellationToken);
        var investmentTotal = investments.Sum(i => InvestmentValueCalculator.Calculate(i, now));

        return bankTotal + investmentTotal;
    }
}
