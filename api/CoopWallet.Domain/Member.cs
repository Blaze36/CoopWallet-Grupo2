namespace CoopWallet.Domain;

public class Member
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string MemberNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = Roles.Socio;
    public bool EmailVerified { get; set; }
    public bool IsBlocked { get; set; }
    public int FailedAccessCount { get; set; }
    public DateTime? LockoutEndUtc { get; set; }
    public string? FcmToken { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public Guid ConcurrencyStamp { get; set; } = Guid.NewGuid();
    public ICollection<Account> Accounts { get; set; } = new List<Account>();
    public ICollection<LoanApplication> LoanApplications { get; set; } = new List<LoanApplication>();
}
