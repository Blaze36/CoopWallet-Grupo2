using CoopWallet.Application.Abstractions;

namespace CoopWallet.Infrastructure.Time;

public sealed class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}
