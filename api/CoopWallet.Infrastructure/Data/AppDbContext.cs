using CoopWallet.Domain;
using Microsoft.EntityFrameworkCore;

namespace CoopWallet.Infrastructure.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Movement> Movements => Set<Movement>();
    public DbSet<Transfer> Transfers => Set<Transfer>();
    public DbSet<IdempotencyRecord> IdempotencyRecords => Set<IdempotencyRecord>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<VerificationToken> VerificationTokens => Set<VerificationToken>();
    public DbSet<LoanApplication> LoanApplications => Set<LoanApplication>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasIndex(x => x.Email).IsUnique();
            entity.HasIndex(x => x.MemberNumber).IsUnique();
            entity.Property(x => x.MemberNumber).HasMaxLength(30);
            entity.Property(x => x.FullName).HasMaxLength(150);
            entity.Property(x => x.Email).HasMaxLength(256);
            entity.Property(x => x.Role).HasMaxLength(30);
            entity.Property(x => x.PasswordHash).HasMaxLength(256);
            entity.Property(x => x.FcmToken).HasMaxLength(4096);
            entity.Property(x => x.ConcurrencyStamp).IsConcurrencyToken();
        });

        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasIndex(x => x.AccountNumber).IsUnique();
            entity.HasIndex(x => x.MemberId).IsUnique();
            entity.Property(x => x.AccountNumber).HasMaxLength(30);
            entity.Property(x => x.Currency).HasMaxLength(3);
            entity.Property(x => x.Balance).HasPrecision(18, 2);
            entity.Property(x => x.ConcurrencyStamp).IsConcurrencyToken();
            entity.HasOne(x => x.Member).WithMany(x => x.Accounts).HasForeignKey(x => x.MemberId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Movement>(entity =>
        {
            entity.HasIndex(x => new { x.AccountId, x.OccurredAtUtc });
            entity.HasIndex(x => x.TransferId);
            entity.Property(x => x.Amount).HasPrecision(18, 2);
            entity.Property(x => x.BalanceAfter).HasPrecision(18, 2);
            entity.Property(x => x.Description).HasMaxLength(500);
            entity.Property(x => x.Type).HasConversion<string>().HasMaxLength(30);
            entity.HasOne(x => x.Account).WithMany().HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Transfer).WithMany().HasForeignKey(x => x.TransferId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Transfer>(entity =>
        {
            entity.HasIndex(x => x.SourceAccountId);
            entity.HasIndex(x => new { x.SenderMemberId, x.Status, x.ConfirmedAtUtc });
            entity.Property(x => x.Amount).HasPrecision(18, 2);
            entity.Property(x => x.SourceBalanceAfter).HasPrecision(18, 2);
            entity.Property(x => x.DestinationBalanceAfter).HasPrecision(18, 2);
            entity.Property(x => x.Description).HasMaxLength(500);
            entity.Property(x => x.OtpHash).HasMaxLength(128);
            entity.Property(x => x.IdempotencyKey).HasMaxLength(128);
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            entity.HasOne(x => x.Sender).WithMany().HasForeignKey(x => x.SenderMemberId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.SourceAccount).WithMany().HasForeignKey(x => x.SourceAccountId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.DestinationAccount).WithMany().HasForeignKey(x => x.DestinationAccountId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<IdempotencyRecord>(entity =>
        {
            entity.HasIndex(x => new { x.MemberId, x.Key }).IsUnique();
            entity.Property(x => x.Key).HasMaxLength(128);
            entity.Property(x => x.ResponseJson).HasMaxLength(4000);
            entity.HasOne<Member>().WithMany().HasForeignKey(x => x.MemberId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Transfer>().WithMany().HasForeignKey(x => x.TransferId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasIndex(x => x.TokenHash).IsUnique();
            entity.HasIndex(x => new { x.MemberId, x.SessionId, x.RevokedAtUtc });
            entity.Property(x => x.TokenHash).HasMaxLength(64);
            entity.Property(x => x.ReplacedByTokenHash).HasMaxLength(64);
            entity.Property(x => x.Device).HasMaxLength(256);
            entity.HasOne<Member>().WithMany().HasForeignKey(x => x.MemberId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<VerificationToken>(entity =>
        {
            entity.HasIndex(x => new { x.MemberId, x.Purpose, x.ExpiresAtUtc });
            entity.Property(x => x.CodeHash).HasMaxLength(64);
            entity.Property(x => x.Purpose).HasConversion<string>().HasMaxLength(30);
            entity.HasOne<Member>().WithMany().HasForeignKey(x => x.MemberId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<LoanApplication>(entity =>
        {
            entity.HasIndex(x => new { x.MemberId, x.Status, x.CreatedAtUtc });
            entity.HasIndex(x => new { x.Status, x.CreatedAtUtc });
            entity.Property(x => x.Amount).HasPrecision(18, 2);
            entity.Property(x => x.AnnualInterestRate).HasPrecision(9, 6);
            entity.Property(x => x.MonthlyPayment).HasPrecision(18, 2);
            entity.Property(x => x.TotalPayment).HasPrecision(18, 2);
            entity.Property(x => x.Purpose).HasMaxLength(300);
            entity.Property(x => x.OfficerComment).HasMaxLength(500);
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            entity.HasOne(x => x.Member).WithMany(x => x.LoanApplications).HasForeignKey(x => x.MemberId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Reviewer).WithMany().HasForeignKey(x => x.ReviewedByMemberId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasIndex(x => new { x.MemberId, x.IsRead, x.CreatedAtUtc });
            entity.Property(x => x.Title).HasMaxLength(150);
            entity.Property(x => x.Message).HasMaxLength(1000);
            entity.Property(x => x.Kind).HasConversion<string>().HasMaxLength(30);
            entity.HasOne<Member>().WithMany().HasForeignKey(x => x.MemberId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
