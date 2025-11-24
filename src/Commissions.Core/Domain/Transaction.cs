namespace Commissions.Core.Domain;

public class Transaction
{
    public long IdTx { get; set; }
    public int IdClient { get; set; }
    public DateTime TxDate { get; set; }
    public decimal Amount { get; set; }
    public string Channel { get; set; } = string.Empty;
    public string? Product { get; set; }
    public string? ExternalRef { get; set; }

    public Client? Client { get; set; }
}
