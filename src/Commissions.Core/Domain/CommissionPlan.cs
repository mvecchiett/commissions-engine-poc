using System.Collections.Generic;
namespace Commissions.Core.Domain;

public class CommissionPlan
{
    public int IdPlan { get; set; }
    public int IdClient { get; set; }
    public string Name { get; set; } = string.Empty;
    public PeriodType Periodicity { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }

    public Client? Client { get; set; }
    public List<CommissionRule> Rules { get; set; } = new();
    public List<CommissionPeriodRule> PeriodRules { get; set; } = new();
}
