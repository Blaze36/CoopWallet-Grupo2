namespace CoopWallet.Domain;

public sealed class ConcurrencyConflictException : Exception
{
    public ConcurrencyConflictException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}

public sealed class DuplicateKeyConflictException : Exception
{
    public DuplicateKeyConflictException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
