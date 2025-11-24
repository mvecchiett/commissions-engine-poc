using Microsoft.OpenApi.Models;
using Commissions.Core.Services;
using Commissions.Core.Domain;
using Commissions.Api.Models;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Commissions API",
        Version = "v1"
    });
});

// Registrar CommissionEngine
builder.Services.AddSingleton<ICommissionEngine, CommissionEngine>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapPost("/api/commissions/calculate", async (
    CommissionCalculationRequest request,
    ICommissionEngine engine,
    CancellationToken cancellationToken) =>
{
    // En este POC, el plan y las transacciones vienen en el body.
    var perTx = await engine.CalculatePerTransactionAsync(request.Plan, request.Transactions, cancellationToken);
    var adjustments = await engine.ApplyPeriodMinimumsAsync(request.Plan, request.Transactions, perTx, cancellationToken);

    var all = perTx.Concat(adjustments).ToList();
    return Results.Ok(all);
})
.WithName("CalculateCommissions")
.Produces<List<CommissionResult>>(StatusCodes.Status200OK);

app.Run();

public partial class Program { }
