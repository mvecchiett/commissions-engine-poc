namespace Commissions.Core.Domain;

public enum RuleType
{
    Flat,
    Percent,
    FlatPlusPercent,
    Tiered
}

public enum PeriodType
{
    Daily,
    Monthly
}

public enum ResultType
{
    PerTransaction,
    PeriodAdjustment
}
