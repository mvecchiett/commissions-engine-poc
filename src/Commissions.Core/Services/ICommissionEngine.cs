using System.Threading.Tasks;
using Commissions.Core.Domain;

namespace Commissions.Core.Services;

public interface ICommissionEngine
{
    Task<IReadOnlyList<CommissionResult>> CalculatePerTransactionAsync(
        CommissionPlan plan,
        IReadOnlyList<Transaction> transactions,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CommissionResult>> ApplyPeriodMinimumsAsync(
        CommissionPlan plan,
        IReadOnlyList<Transaction> transactions,
        IReadOnlyList<CommissionResult> perTransactionResults,
        CancellationToken cancellationToken = default);
}
