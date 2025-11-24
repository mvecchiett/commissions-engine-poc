using Commissions.Api.Models;
using Commissions.Core.Domain;
using Commissions.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace Commissions.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CommissionsController : ControllerBase
{
    private readonly ICommissionEngine _engine;

    public CommissionsController(ICommissionEngine engine)
    {
        _engine = engine;
    }

    /// <summary>
    /// Calcula comisiones por transacción y ajustes por mínimos de período
    /// para un plan y un conjunto de transacciones dados.
    /// </summary>
    [HttpPost("calculate")]
    public async Task<IActionResult> Calculate([FromBody] CommissionCalculationRequest request)
    {
        if (request is null || request.Plan is null)
            return BadRequest("Debe enviar un plan de comisiones y transacciones.");

        CommissionPlan plan = request.Plan;
        var transactions = request.Transactions;

        var perTx = await _engine.CalculatePerTransactionAsync(plan, transactions);
        var adjustments = await _engine.ApplyPeriodMinimumsAsync(plan, transactions, perTx);

        var all = perTx.Concat(adjustments).ToList();

        return Ok(all);
    }
}
