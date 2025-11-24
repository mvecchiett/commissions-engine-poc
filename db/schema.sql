-- Esquema básico sugerido para persistir comisiones.
-- No es utilizado directamente por la API actual, pero sirve como base
-- para una futura integración con EF Core o Dapper.

CREATE TABLE Clients (
    IdClient        INT IDENTITY(1,1) PRIMARY KEY,
    Name            NVARCHAR(100) NOT NULL
);

CREATE TABLE CommissionPlans (
    IdPlan          INT IDENTITY(1,1) PRIMARY KEY,
    IdClient        INT NOT NULL,
    Name            NVARCHAR(100) NOT NULL,
    Periodicity     VARCHAR(20) NOT NULL, -- 'Daily', 'Monthly'
    ValidFrom       DATE NOT NULL,
    ValidTo         DATE NULL,
    CONSTRAINT FK_CommissionPlans_Clients
        FOREIGN KEY (IdClient) REFERENCES Clients (IdClient)
);

CREATE TABLE CommissionRules (
    IdRule          INT IDENTITY(1,1) PRIMARY KEY,
    IdPlan          INT NOT NULL,
    Channel         VARCHAR(20) NULL,  -- 'Branch', 'Online', NULL = ambos
    Product         NVARCHAR(50) NULL,
    RuleType        VARCHAR(20) NOT NULL, -- 'Flat', 'Percent', 'FlatPlusPercent', 'Tiered'
    AmountFrom      DECIMAL(18,2) NULL,
    AmountTo        DECIMAL(18,2) NULL,
    FlatAmount      DECIMAL(18,2) NULL,
    Percentage      DECIMAL(9,6) NULL, -- 0.015 = 1.5%
    Priority        INT NOT NULL DEFAULT 1,
    CONSTRAINT FK_CommissionRules_CommissionPlans
        FOREIGN KEY (IdPlan) REFERENCES CommissionPlans (IdPlan)
);

CREATE TABLE CommissionTiers (
    IdTier          INT IDENTITY(1,1) PRIMARY KEY,
    IdRule          INT NOT NULL,
    AmountFrom      DECIMAL(18,2) NOT NULL,
    AmountTo        DECIMAL(18,2) NOT NULL,
    FlatAmount      DECIMAL(18,2) NULL,
    Percentage      DECIMAL(9,6) NULL,
    CONSTRAINT FK_CommissionTiers_CommissionRules
        FOREIGN KEY (IdRule) REFERENCES CommissionRules (IdRule)
);

CREATE TABLE CommissionPeriodRules (
    IdPeriodRule        INT IDENTITY(1,1) PRIMARY KEY,
    IdPlan              INT NOT NULL,
    PeriodType          VARCHAR(20) NOT NULL, -- 'Daily', 'Monthly'
    MinCommissionAmount DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_CommissionPeriodRules_CommissionPlans
        FOREIGN KEY (IdPlan) REFERENCES CommissionPlans (IdPlan)
);

CREATE TABLE Transactions (
    IdTx            BIGINT IDENTITY(1,1) PRIMARY KEY,
    IdClient        INT NOT NULL,
    TxDate          DATETIME2(0) NOT NULL,
    Amount          DECIMAL(18,2) NOT NULL,
    Channel         VARCHAR(20) NOT NULL,    -- 'Branch', 'Online', etc.
    Product         NVARCHAR(50) NULL,
    ExternalRef     NVARCHAR(100) NULL,
    CONSTRAINT FK_Transactions_Clients
        FOREIGN KEY (IdClient) REFERENCES Clients (IdClient)
);

CREATE TABLE CommissionResults (
    IdResult        BIGINT IDENTITY(1,1) PRIMARY KEY,
    IdTx            BIGINT NULL,      -- NULL para ajustes de período
    IdRule          INT NULL,
    IdPeriodRule    INT NULL,
    PeriodStart     DATE NULL,
    PeriodEnd       DATE NULL,
    CommissionAmount DECIMAL(18,2) NOT NULL,
    ResultType      VARCHAR(20) NOT NULL, -- 'PerTransaction', 'PeriodAdjustment'
    CreatedAt       DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    Metadata        NVARCHAR(MAX) NULL,
    CONSTRAINT FK_CommissionResults_Transactions
        FOREIGN KEY (IdTx) REFERENCES Transactions (IdTx),
    CONSTRAINT FK_CommissionResults_CommissionRules
        FOREIGN KEY (IdRule) REFERENCES CommissionRules (IdRule),
    CONSTRAINT FK_CommissionResults_CommissionPeriodRules
        FOREIGN KEY (IdPeriodRule) REFERENCES CommissionPeriodRules (IdPeriodRule)
);
