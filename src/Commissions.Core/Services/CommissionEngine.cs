using System.Threading.Tasks;
using Commissions.Core.Domain;

namespace Commissions.Core.Services;

public class CommissionEngine : ICommissionEngine
{
    public Task<IReadOnlyList<CommissionResult>> CalculatePerTransactionAsync(
        CommissionPlan plan,
        IReadOnlyList<Transaction> transactions,
        CancellationToken cancellationToken = default)
    {
        var results = new List<CommissionResult>();

        foreach (var tx in transactions)
        {
            var rule = SelectRuleForTransaction(plan, tx);
            if (rule is null)
                continue;

            var amount = CalculateFee(rule, tx.Amount);

            results.Add(new CommissionResult
            {
                IdTx = tx.IdTx,
                IdRule = rule.IdRule,
                CommissionAmount = amount,
                ResultType = ResultType.PerTransaction,
                CreatedAt = DateTime.UtcNow,
                Metadata = $"RuleType={rule.RuleType};Channel={tx.Channel};Amount={tx.Amount}"
            });
        }

        return Task.FromResult<IReadOnlyList<CommissionResult>>(results);
    }

    public Task<IReadOnlyList<CommissionResult>> ApplyPeriodMinimumsAsync(
        CommissionPlan plan,
        IReadOnlyList<Transaction> transactions,
        IReadOnlyList<CommissionResult> perTransactionResults,
        CancellationToken cancellationToken = default)
    {
        var results = new List<CommissionResult>();

        foreach (var periodRule in plan.PeriodRules)
        {
            var groups = GroupByPeriod(periodRule, transactions, perTransactionResults);

            foreach (var group in groups)
            {
                var total = group.TotalCommission;
                if (total >= periodRule.MinCommissionAmount)
                    continue;

                var adjustment = periodRule.MinCommissionAmount - total;

                results.Add(new CommissionResult
                {
                    IdTx = null,
                    IdRule = null,
                    IdPeriodRule = periodRule.IdPeriodRule,
                    PeriodStart = group.PeriodStart,
                    PeriodEnd = group.PeriodEnd,
                    CommissionAmount = adjustment,
                    ResultType = ResultType.PeriodAdjustment,
                    CreatedAt = DateTime.UtcNow,
                    Metadata = $"Min={periodRule.MinCommissionAmount};Total={total}"
                });
            }
        }

        return Task.FromResult<IReadOnlyList<CommissionResult>>(results);
    }

    private CommissionRule? SelectRuleForTransaction(CommissionPlan plan, Transaction tx)
    {
        var candidates = plan.Rules
            .Where(r => r.RuleType != RuleType.Tiered || r.Tiers.Count > 0)
            .Where(r => r.Channel == null || r.Channel == tx.Channel)
            .Where(r => r.Product == null || r.Product == tx.Product)
            .Where(r => !r.AmountFrom.HasValue || tx.Amount >= r.AmountFrom.Value)
            .Where(r => !r.AmountTo.HasValue   || tx.Amount <= r.AmountTo.Value)
            .OrderByDescending(r => r.Priority)
            .ToList();

        return candidates.FirstOrDefault();
    }

    private decimal CalculateFee(CommissionRule rule, decimal amount)
    {
        return rule.RuleType switch
        {
            RuleType.Flat => rule.FlatAmount ?? 0m,
            RuleType.Percent => amount * (rule.Percentage ?? 0m),
            RuleType.FlatPlusPercent =>
                (rule.FlatAmount ?? 0m) + amount * (rule.Percentage ?? 0m),
            RuleType.Tiered => CalculateTieredFee(rule, amount),
            _ => 0m
        };
    }

    private decimal CalculateTieredFee(CommissionRule rule, decimal amount)
    {
        var tier = rule.Tiers
            .Where(t => amount >= t.AmountFrom && amount <= t.AmountTo)
            .OrderBy(t => t.AmountFrom)
            .FirstOrDefault();

        if (tier is null)
            return 0m;

        var flat = tier.FlatAmount ?? 0m;
        var percent = tier.Percentage ?? 0m;
        return flat + amount * percent;
    }

    private sealed record PeriodGroup(DateTime PeriodStart, DateTime PeriodEnd, decimal TotalCommission);

    private IEnumerable<PeriodGroup> GroupByPeriod(
        CommissionPeriodRule periodRule,
        IReadOnlyList<Transaction> transactions,
        IReadOnlyList<CommissionResult> perTxResults)
    {
        var txById = transactions.ToDictionary(t => t.IdTx, t => t);

        var groups = perTxResults
            .Where(r => r.ResultType == ResultType.PerTransaction && r.IdTx.HasValue)
            .Select(r =>
            {
                var tx = txById[r.IdTx!.Value];
                var date = tx.TxDate.Date;

                DateTime start, end;
                if (periodRule.PeriodType == PeriodType.Daily)
                {
                    start = date;
                    end = date;
                }
                else
                {
                    start = new DateTime(date.Year, date.Month, 1);
                    end = start.AddMonths(1).AddDays(-1);
                }

                return new
                {
                    PeriodStart = start,
                    PeriodEnd = end,
                    r.CommissionAmount
                };
            })
            .GroupBy(x => new { x.PeriodStart, x.PeriodEnd })
            .Select(g => new PeriodGroup(
                g.Key.PeriodStart,
                g.Key.PeriodEnd,
                g.Sum(x => x.CommissionAmount)));

        return groups;
    }
}
