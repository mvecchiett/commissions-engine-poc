using System.Collections.Generic;
namespace Commissions.Core.Domain;

public class CommissionTier
{
    public int IdTier { get; set; }
    public int IdRule { get; set; }
    public decimal AmountFrom { get; set; }
    public decimal AmountTo { get; set; }
    public decimal? FlatAmount { get; set; }
    public decimal? Percentage { get; set; }

    public CommissionRule? Rule { get; set; }
}
