namespace Commissions.Core.Domain;

public class CommissionPeriodRule
{
    public int IdPeriodRule { get; set; }
    public int IdPlan { get; set; }
    public PeriodType PeriodType { get; set; }
    public decimal MinCommissionAmount { get; set; }

    public CommissionPlan? Plan { get; set; }
}
