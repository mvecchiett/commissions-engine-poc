using System.Collections.Generic;
namespace Commissions.Core.Domain;

public class CommissionRule
{
    public int IdRule { get; set; }
    public int IdPlan { get; set; }
    public string? Channel { get; set; }
    public string? Product { get; set; }
    public RuleType RuleType { get; set; }
    public decimal? AmountFrom { get; set; }
    public decimal? AmountTo { get; set; }
    public decimal? FlatAmount { get; set; }
    public decimal? Percentage { get; set; }
    public int Priority { get; set; }

    public CommissionPlan? Plan { get; set; }
    public List<CommissionTier> Tiers { get; set; } = new();
}
