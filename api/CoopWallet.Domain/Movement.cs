namespace CoopWallet.Domain;

public class Movement
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid AccountId { get; set; }
    public Guid? TransferId { get; set; }
    public MovementType Type { get; set; }
    public decimal Amount { get; set; }
    public decimal BalanceAfter { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime OccurredAtUtc { get; set; }
    public Account Account { get; set; } = null!;
    public Transfer? Transfer { get; set; }
}
