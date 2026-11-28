namespace CoopWallet.Domain;

public enum MovementType
{
    Deposit,
    Debit,
    Credit,
    TransferDebit,
    TransferCredit,
    LoanDisbursement,
    Adjustment
}

public enum TransferStatus
{
    PendingOtp,
    Completed,
    Failed
}

public enum VerificationPurpose
{
    EmailVerification,
    PasswordReset
}

public enum LoanStatus
{
    Pending,
    Approved,
    Rejected
}

public enum NotificationKind
{
    General,
    Security,
    Transfer,
    Loan,
    Account
}
