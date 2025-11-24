-- Datos de ejemplo: un cliente físico y uno online.

INSERT INTO Clients (Name) VALUES ('Cliente Bath Sucursales'); -- IdClient = 1
INSERT INTO Clients (Name) VALUES ('Plataforma Online X');      -- IdClient = 2

-- Plan para Cliente Bath: $10 por transacción, mínimo mensual $500
INSERT INTO CommissionPlans (IdClient, Name, Periodicity, ValidFrom, ValidTo)
VALUES (1, 'Plan Bath Flat + Min', 'Monthly', '2025-01-01', NULL); -- IdPlan = 1 (asumido)

INSERT INTO CommissionRules (IdPlan, Channel, Product, RuleType, FlatAmount, Percentage, Priority)
VALUES (1, NULL, NULL, 'Flat', 10.00, NULL, 1);

INSERT INTO CommissionPeriodRules (IdPlan, PeriodType, MinCommissionAmount)
VALUES (1, 'Monthly', 500.00);

-- Plan para Plataforma Online X: 1.5% por transacción, sin mínimo
INSERT INTO CommissionPlans (IdClient, Name, Periodicity, ValidFrom, ValidTo)
VALUES (2, 'Plan Online Percent', 'Monthly', '2025-01-01', NULL); -- IdPlan = 2 (asumido)

INSERT INTO CommissionRules (IdPlan, Channel, Product, RuleType, FlatAmount, Percentage, Priority)
VALUES (2, 'Online', NULL, 'Percent', NULL, 0.015, 1);
