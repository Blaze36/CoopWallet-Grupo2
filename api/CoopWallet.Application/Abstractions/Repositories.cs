using CoopWallet.Application.Dto;
using CoopWallet.Domain;

namespace CoopWallet.Application.Abstractions;

public interface IMemberRepository
{
    Task<Member?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Member?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default);
    Task<Member?> GetByMemberNumberAsync(string memberNumber, CancellationToken cancellationToken = default);
    Task<PagedResult<AdminMemberResponse>> GetAdminMembersAsync(MemberAdminQuery query, CancellationToken cancellationToken = default);
    Task AddAsync(Member member, CancellationToken cancellationToken = default);
}

public interface IAccountRepository
{
    Task<Account?> GetByIdAsync(Guid id, bool tracking = false, CancellationToken cancellationToken = default);
    Task<Account?> GetByMemberIdAsync(Guid memberId, bool tracking = false, CancellationToken cancellationToken = default);
    Task<Account?> GetByNumberAsync(string accountNumber, CancellationToken cancellationToken = default);
    Task<Account?> GetByIdOrNumberAsync(string accountIdOrNumber, CancellationToken cancellationToken = default);
    Task AddAsync(Account account, CancellationToken cancellationToken = default);
}

public interface ITransferRepository
{
    Task<Transfer?> GetByIdAsync(Guid id, bool tracking = false, CancellationToken cancellationToken = default);
    Task<Transfer?> GetLatestPendingMatchingAsync(Guid memberId, Guid sourceAccountId, Guid destinationAccountId, decimal amount, DateTime nowUtc, CancellationToken cancellationToken = default);
    Task<decimal> GetCompletedDailyTotalAsync(Guid sourceAccountId, DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default);
    Task<IdempotencyRecord?> GetByIdempotencyKeyAsync(Guid memberId, string key, bool tracking = false, CancellationToken cancellationToken = default);
    Task AddAsync(Transfer transfer, CancellationToken cancellationToken = default);
    Task AddIdempotencyRecordAsync(IdempotencyRecord record, CancellationToken cancellationToken = default);
}

public interface IMovementRepository
{
    Task AddAsync(Movement movement, CancellationToken cancellationToken = default);
    Task<PagedResult<MovementResponse>> GetForMemberAsync(Guid memberId, MovementQuery query, CancellationToken cancellationToken = default);
    Task<PagedResult<MovementResponse>> GetForAccountAsync(Guid accountId, MovementQuery query, CancellationToken cancellationToken = default);
    Task<PagedResult<TransactionReportRow>> GetReportAsync(TransactionReportQuery query, CancellationToken cancellationToken = default);
}

public interface ILoanRepository
{
    Task<LoanApplication?> GetByIdAsync(Guid id, bool tracking = false, CancellationToken cancellationToken = default);
    Task<PagedResult<LoanApplication>> GetForMemberAsync(Guid memberId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<PagedResult<LoanApplication>> GetByStatusAsync(LoanStatus status, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task AddAsync(LoanApplication loan, CancellationToken cancellationToken = default);
}

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken cancellationToken = default);
    Task AddAsync(RefreshToken token, CancellationToken cancellationToken = default);
    Task RevokeSessionAsync(Guid memberId, Guid sessionId, DateTime revokedAtUtc, string? replacementHash = null, CancellationToken cancellationToken = default);
    Task RevokeAllAsync(Guid memberId, DateTime revokedAtUtc, CancellationToken cancellationToken = default);
}

public interface IVerificationTokenRepository
{
    Task<VerificationToken?> GetActiveAsync(Guid memberId, VerificationPurpose purpose, CancellationToken cancellationToken = default);
    Task AddAsync(VerificationToken token, CancellationToken cancellationToken = default);
    Task InvalidateActiveAsync(Guid memberId, VerificationPurpose purpose, DateTime nowUtc, CancellationToken cancellationToken = default);
}

public interface INotificationRepository
{
    Task AddAsync(Notification notification, CancellationToken cancellationToken = default);
    Task<PagedResult<NotificationResponse>> GetForMemberAsync(Guid memberId, NotificationQuery query, CancellationToken cancellationToken = default);
    Task<Notification?> GetByIdAsync(Guid id, bool tracking = false, CancellationToken cancellationToken = default);
}
