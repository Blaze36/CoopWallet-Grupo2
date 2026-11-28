namespace CoopWallet.Domain;

public class Transfer
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SenderMemberId { get; set; }
    public Guid SourceAccountId { get; set; }
    public Guid DestinationAccountId { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public TransferStatus Status { get; set; } = TransferStatus.PendingOtp;
    public string OtpHash { get; set; } = string.Empty;
    public DateTime OtpExpiresAtUtc { get; set; }
    public int OtpAttempts { get; set; }
    public string? IdempotencyKey { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? ConfirmedAtUtc { get; set; }
    public decimal? SourceBalanceAfter { get; set; }
    public decimal? DestinationBalanceAfter { get; set; }
    public Member Sender { get; set; } = null!;
    public Account SourceAccount { get; set; } = null!;
    public Account DestinationAccount { get; set; } = null!;
}
