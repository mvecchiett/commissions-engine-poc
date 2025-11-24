using System.Collections.Generic;
using Commissions.Core.Domain;

namespace Commissions.Api.Models;

public class CommissionCalculationRequest
{
    public CommissionPlan Plan { get; set; } = new();
    public List<Transaction> Transactions { get; set; } = new();
}
