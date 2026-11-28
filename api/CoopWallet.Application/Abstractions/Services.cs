using CoopWallet.Application.Dto;
using CoopWallet.Domain;

namespace CoopWallet.Application.Abstractions;

public interface IAuthService
{
    Task<RegisterResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    Task<MessageResponse> VerifyEmailAsync(VerifyEmailRequest request, CancellationToken cancellationToken = default);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<AuthResponse> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default);
    Task LogoutAsync(LogoutRequest request, CancellationToken cancellationToken = default);
    Task<MessageResponse> ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default);
    Task<MessageResponse> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken = default);
}

public interface IAccountService
{
    Task<AccountResponse> GetMyAccountAsync(Guid memberId, CancellationToken cancellationToken = default);
    Task<PagedResult<MovementResponse>> GetMyMovementsAsync(Guid memberId, MovementQuery query, CancellationToken cancellationToken = default);
    Task<PagedResult<MobileAccountResponse>> GetMyAccountsAsync(Guid memberId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<PagedResult<MovementResponse>> GetMyAccountMovementsAsync(Guid memberId, string accountIdOrNumber, MobileMovementQuery query, CancellationToken cancellationToken = default);
}

public interface ITransferService
{
    Task<TransferOtpResponse> CreateOtpAsync(Guid memberId, CreateTransferOtpRequest request, CancellationToken cancellationToken = default);
    Task<TransferReceiptResponse> ConfirmAsync(Guid memberId, Guid transferId, string? idempotencyKey, ConfirmTransferRequest request, CancellationToken cancellationToken = default);
    Task<TransferReceiptResponse> ConfirmMobileAsync(Guid memberId, string? idempotencyKey, MobileTransferRequest request, CancellationToken cancellationToken = default);
    Task<TransferReceiptResponse> GetReceiptAsync(Guid memberId, Guid transferId, CancellationToken cancellationToken = default);
}

public interface ILoanService
{
    Task<LoanSimulationResponse> SimulateAsync(LoanSimulationQuery query, CancellationToken cancellationToken = default);
    Task<LoanApplicationResponse> ApplyAsync(Guid memberId, CreateLoanRequest request, CancellationToken cancellationToken = default);
    Task<PagedResult<LoanApplicationResponse>> GetMineAsync(Guid memberId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<PagedResult<LoanApplicationResponse>> GetPendingAsync(Guid actorMemberId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<LoanApplicationResponse> ReviewAsync(Guid actorMemberId, Guid loanId, LoanDecisionRequest request, CancellationToken cancellationToken = default);
}

public interface IAdminService
{
    Task<PagedResult<AdminMemberResponse>> GetMembersAsync(Guid actorMemberId, MemberAdminQuery query, CancellationToken cancellationToken = default);
    Task<AdminMemberResponse> SetBlockedAsync(Guid actorMemberId, Guid memberId, UpdateMemberBlockRequest request, CancellationToken cancellationToken = default);
    Task<PagedResult<TransactionReportRow>> GetTransactionReportAsync(Guid actorMemberId, TransactionReportQuery query, CancellationToken cancellationToken = default);
}

public interface INotificationService
{
    Task CreateAsync(Guid memberId, string title, string message, NotificationKind kind, Guid? relatedEntityId = null, CancellationToken cancellationToken = default);
    Task<PagedResult<NotificationResponse>> GetMineAsync(Guid memberId, NotificationQuery query, CancellationToken cancellationToken = default);
    Task MarkReadAsync(Guid memberId, Guid notificationId, CancellationToken cancellationToken = default);
}
