using System.Collections.Generic;
namespace Commissions.Core.Domain;

public class CommissionResult
{
    public long IdResult { get; set; }
    public long? IdTx { get; set; }
    public int? IdRule { get; set; }
    public int? IdPeriodRule { get; set; }
    public DateTime? PeriodStart { get; set; }
    public DateTime? PeriodEnd { get; set; }
    public decimal CommissionAmount { get; set; }
    public ResultType ResultType { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? Metadata { get; set; }
}
