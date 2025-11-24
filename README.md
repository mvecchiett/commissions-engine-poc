# Commissions Engine POC (.NET 8)

Proof-of-concept of a configurable commissions engine for banking / payments scenarios, built with .NET 8 and a clean domain-centric design.

The goal is to model a realistic, but focused, use case:

- Per-transaction commissions (flat, percentage, flat + percentage, tiered).
- Minimum guaranteed commission per period (daily / monthly) with automatic adjustments.
- Multiple clients and channels (e.g. branch vs online).
- A small, testable engine that can later be plugged into a real database and containerized.

> 💡 This is not a full product, but a *laboratory project* to demonstrate backend design, domain modeling and testable business rules in .NET 8.

---

## Quick Spanish summary / Resumen rápido

Motor de cálculo de comisiones configurable orientado a escenarios bancarios:

- Reglas por transacción (monto fijo, porcentaje, fijo + % y escalonado).
- Mínimo garantizado por período (diario / mensual) con generación de ajustes.
- Soporta múltiples clientes, canales y productos.
- Pensado como POC de arquitectura backend en .NET 8 para portfolio / entrevistas.

---

## Domain model

The `Commissions.Core` project contains the domain entities and the calculation engine:

- `Client`  
  Basic client (bank / partner) entity.

- `CommissionPlan`  
  A plan of commissions for a client, with:
  - `Periodicity` (e.g. monthly).
  - A list of `CommissionRule`.
  - A list of `CommissionPeriodRule` (minimum per period).

- `CommissionRule`  
  Per-transaction rules:
  - `RuleType`: `Flat`, `Percent`, `FlatPlusPercent`, `Tiered`.
  - Optional filters: `Channel`, `Product`.
  - Optional amount ranges: `AmountFrom`, `AmountTo`.
  - Priority for rule selection.

- `CommissionTier`  
  Used when `RuleType = Tiered`:
  - Ranges of amounts with their own flat/percent combination.

- `CommissionPeriodRule`  
  Minimum commission per period:
  - `PeriodType`: `Daily` or `Monthly`.
  - `MinCommissionAmount`: target to reach in that period.

- `Transaction`  
  The input to the engine:
  - `TxDate`, `Amount`, `Channel`, optional `Product`, etc.

- `CommissionResult`  
  Output of the engine:
  - `ResultType`:
    - `PerTransaction` → commission per tx.
    - `PeriodAdjustment` → adjustment to meet the minimum.
  - For adjustments, `IdTx` is `null` and the period (`PeriodStart`, `PeriodEnd`) is filled.

---

## Project structure

```text
CommissionsPoc/
├── db/
│   ├── schema.sql           # Example SQL Server schema (not used by the API yet)
│   └── seed.sql             # Minimal seed data for a "branch" client
├── src/
│   ├── Commissions.Core/    # Domain model + CommissionEngine
│   └── Commissions.Api/     # Minimal API (.NET 8) exposing the engine
└── tests/
    └── Commissions.Tests/   # xUnit tests for the engine
```

### `Commissions.Core`

- Pure domain & logic:
  - `CommissionEngine` implements:
    - `CalculatePerTransactionAsync(...)`
    - `ApplyPeriodMinimumsAsync(...)`
- No data access, no framework coupling → easy to test and reuse.

### `Commissions.Api`

- .NET 8 minimal API:
  - Single endpoint:

    ```http
    POST /api/commissions/calculate
    ```

  - Accepts a `CommissionPlan` + a list of `Transaction` in the request body.
  - Returns a list of `CommissionResult` (per tx + period adjustments).

### `Commissions.Tests`

- xUnit tests for the engine:
  - Example: a plan with `$10` per transaction and a monthly minimum of `$500`
    generates per-tx commissions plus a period adjustment if the total is below the minimum.

---

## How to run it locally

### Prerequisites

- .NET 8 SDK

### Restore & run tests

```bash
dotnet restore
dotnet test
```

### Run the API

From the solution root:

```bash
dotnet run --project src/Commissions.Api/Commissions.Api.csproj
```

The API will listen on `http://localhost:{port}` (check the console or `launchSettings.json`), with Swagger UI available at:

```text
http://localhost:{port}/swagger
```

---

## Example request / response

### Request

```http
POST /api/commissions/calculate
```

Body example:

```json
{
  "plan": {
    "idPlan": 1,
    "idClient": 1,
    "name": "Plan Bath 2025",
    "periodicity": 1,
    "rules": [
      {
        "idRule": 1,
        "ruleType": 0,
        "flatAmount": 10,
        "percentage": 0,
        "priority": 1,
        "channel": "Branch"
      }
    ],
    "periodRules": [
      {
        "idPeriodRule": 1,
        "periodType": 1,
        "minCommissionAmount": 50
      }
    ]
  },
  "transactions": [
    {
      "idTx": 1,
      "idClient": 1,
      "txDate": "2025-01-10T00:00:00",
      "amount": 100,
      "channel": "Branch"
    },
    {
      "idTx": 2,
      "idClient": 1,
      "txDate": "2025-01-11T00:00:00",
      "amount": 200,
      "channel": "Branch"
    }
  ]
}
```

### Response (simplified)

```json
[
  {
    "idTx": 1,
    "commissionAmount": 10,
    "resultType": 0,
    "metadata": "RuleType=Flat;Channel=Branch;Amount=100"
  },
  {
    "idTx": 2,
    "commissionAmount": 10,
    "resultType": 0,
    "metadata": "RuleType=Flat;Channel=Branch;Amount=200"
  },
  {
    "idTx": null,
    "idPeriodRule": 1,
    "periodStart": "2025-01-01T00:00:00",
    "periodEnd": "2025-01-31T00:00:00",
    "commissionAmount": 30,
    "resultType": 1,
    "metadata": "Min=50;Total=20"
  }
]
```

Explanation:

- Two transactions → 2 × 10 = 20 in per-tx commissions.
- Monthly minimum = 50 → the engine generates a period adjustment of 30.

---

## Database scripts (optional)

The `db/` folder contains a possible SQL Server schema:

- `Clients`, `CommissionPlans`, `CommissionRules`, `CommissionTiers`,
  `CommissionPeriodRules`, `Transactions`, `CommissionResults`.

The current POC keeps the engine in memory and receives the plan + transactions in the request body.  
A natural next step would be adding a persistence layer with EF Core using this schema.

---

## Possible extensions / roadmap

Ideas for future iterations:

- Add EF Core and a repository layer for plans & transactions.
- Implement multi-client scenarios with different plans per client.
- Add more complex tiered rules (by volume, number of transactions, etc.).
- Add “per-channel” or “per-product” minimums in addition to global ones.
- Containerize the API with Docker and orchestrate it with Docker Compose / Kubernetes.
- Integrate with message queues to process large daily batches asynchronously.

---

## Why this POC

This repository is part of a personal portfolio and is used to:

- Discuss commissions logic in banking / payments interviews.
- Demonstrate:
  - domain-driven thinking (even in a small scope),
  - clean separation between domain, API and persistence,
  - testability of business rules in .NET 8.
- Serve as a starting point for more realistic internal tools or prototypes.
