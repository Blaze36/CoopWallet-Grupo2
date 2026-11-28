namespace CoopWallet.Domain;

public class LoanApplication
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid MemberId { get; set; }
    public decimal Amount { get; set; }
    public int TermMonths { get; set; }
    public LoanType LoanType { get; set; } = LoanType.Personal;
    public decimal AnnualInterestRate { get; set; }
    public decimal MonthlyPayment { get; set; }
    public decimal TotalPayment { get; set; }
    public string Purpose { get; set; } = string.Empty;
    public LoanStatus Status { get; set; } = LoanStatus.Pending;
    public string? OfficerComment { get; set; }
    public Guid? ReviewedByMemberId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }
    public Member Member { get; set; } = null!;
    public Member? Reviewer { get; set; }
}
