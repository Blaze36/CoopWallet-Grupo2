namespace CoopWallet.Domain;

public static class TransferRules
{
    public const decimal MinimumAmount = 0.01m;
    public const decimal MaximumAmount = 50_000m;
    public const decimal DailyLimit = 10_000m;
    public const int MaximumOtpAttempts = 5;
    public static readonly TimeSpan OtpLifetime = TimeSpan.FromMinutes(5);
    public const int MaximumConcurrencyRetries = 3;
}

public static class LoanRules
{
    public const decimal MinimumAmount = 500m;
    public const decimal MaximumAmount = 100_000m;
    public const int PersonalMinimumTermMonths = 6;
    public const int PersonalMaximumTermMonths = 36;
    public const int ConsumptionMinimumTermMonths = 6;
    public const int ConsumptionMaximumTermMonths = 24;
    public const decimal PersonalAnnualInterestRate = 0.18m;
    public const decimal ConsumptionAnnualInterestRate = 0.15m;
    public const decimal Fees = 0m;

    public static int MaximumTermMonths(LoanType type) => type == LoanType.Consumo
        ? ConsumptionMaximumTermMonths
        : PersonalMaximumTermMonths;

    public static decimal AnnualInterestRate(LoanType type) => type == LoanType.Consumo
        ? ConsumptionAnnualInterestRate
        : PersonalAnnualInterestRate;
}

public static class SecurityRules
{
    public const int MaximumFailedLogins = 5;
    public static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);
    public const int VerificationCodeLifetimeMinutes = 15;
    public const int MaximumCodeAttempts = 5;
}
