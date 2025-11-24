using System;
using System.Threading.Tasks;
using System.Linq;
using Commissions.Core.Domain;
using Commissions.Core.Services;
using System.Collections.Generic;
using Xunit;

namespace Commissions.Tests;

public class CommissionEngineTests
{
    [Fact]
    public async Task FlatRule_Calculates_Fixed_Amount_Per_Transaction()
    {
        // Arrange
        var engine = new CommissionEngine();

        var plan = new CommissionPlan
        {
            IdPlan = 1,
            Name = "Plan Flat",
            Periodicity = PeriodType.Monthly,
            Rules =
            {
                new CommissionRule
                {
                    IdRule = 1,
                    RuleType = RuleType.Flat,
                    FlatAmount = 10m,
                    Priority = 1
                }
            }
        };

        var transactions = new List<Transaction>
        {
            new() { IdTx = 1, Amount = 100m, TxDate = new DateTime(2025, 1, 10), Channel = "Branch" },
            new() { IdTx = 2, Amount = 200m, TxDate = new DateTime(2025, 1, 11), Channel = "Branch" }
        };

        // Act
        var perTx = await engine.CalculatePerTransactionAsync(plan, transactions);

        // Assert
        Assert.Equal(2, perTx.Count);
        Assert.All(perTx, r => Assert.Equal(10m, r.CommissionAmount));
    }

    [Fact]
    public async Task PeriodMinimum_Generates_Adjustment_When_Total_Is_Less_Than_Minimum()
    {
        // Arrange
        var engine = new CommissionEngine();

        var plan = new CommissionPlan
        {
            IdPlan = 1,
            Name = "Plan Flat + Min",
            Periodicity = PeriodType.Monthly,
            Rules =
            {
                new CommissionRule
                {
                    IdRule = 1,
                    RuleType = RuleType.Flat,
                    FlatAmount = 10m,
                    Priority = 1
                }
            },
            PeriodRules =
            {
                new CommissionPeriodRule
                {
                    IdPeriodRule = 1,
                    PeriodType = PeriodType.Monthly,
                    MinCommissionAmount = 50m
                }
            }
        };

        var transactions = new List<Transaction>
        {
            new() { IdTx = 1, Amount = 100m, TxDate = new DateTime(2025, 1, 10), Channel = "Branch" },
            new() { IdTx = 2, Amount = 200m, TxDate = new DateTime(2025, 1, 11), Channel = "Branch" }
        };

        var perTx = await engine.CalculatePerTransactionAsync(plan, transactions);

        // Act
        var adjustments = await engine.ApplyPeriodMinimumsAsync(plan, transactions, perTx);

        // Assert
        Assert.Single(adjustments);
        var adj = adjustments.Single();
        // 2 trx * 10 = 20, mínimo 50 => ajuste 30
        Assert.Equal(30m, adj.CommissionAmount);
    }
}
