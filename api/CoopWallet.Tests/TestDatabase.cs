using CoopWallet.Application.Abstractions;
using CoopWallet.Application.Options;
using CoopWallet.Application.Services;
using CoopWallet.Domain;
using CoopWallet.Infrastructure.Data;
using CoopWallet.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace CoopWallet.Tests;

public sealed class FixedClock(DateTime now) : IClock
{
    public DateTime UtcNow { get; set; } = now;
}

public sealed class TestDatabase : IAsyncLifetime
{
    public static readonly Guid SocioOne = Guid.Parse("10000000-0000-0000-0000-000000000001");
    public static readonly Guid SocioTwo = Guid.Parse("10000000-0000-0000-0000-000000000002");
    public static readonly Guid Official = Guid.Parse("10000000-0000-0000-0000-000000000003");
    public static readonly Guid AccountOne = Guid.Parse("20000000-0000-0000-0000-000000000001");
    public static readonly Guid AccountTwo = Guid.Parse("20000000-0000-0000-0000-000000000002");
    public readonly FixedClock Clock = new(new DateTime(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc));
    public readonly Mock<INotificationService> Notifications = new();
    public readonly Mock<IEmailSender> Emails = new();
    public readonly DemoModeOptions DemoMode = new() { Enabled = true };

    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private readonly DbContextOptions<AppDbContext> _options;

    public TestDatabase()
    {
        _options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;
    }

    public AppDbContext Context { get; private set; } = null!;
    public UnitOfWork UnitOfWork { get; private set; } = null!;
    public SqliteConnection Connection => _connection;

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();
        Context = new AppDbContext(_options);
        await Context.Database.EnsureCreatedAsync();
        Context.Members.AddRange(
            new Member { Id = SocioOne, MemberNumber = "TEST-001", FullName = "Socio Uno", Email = "uno@test.local", Role = Roles.Socio, EmailVerified = true, CreatedAtUtc = Clock.UtcNow },
            new Member { Id = SocioTwo, MemberNumber = "TEST-002", FullName = "Socio Dos", Email = "dos@test.local", Role = Roles.Socio, EmailVerified = true, CreatedAtUtc = Clock.UtcNow },
            new Member { Id = Official, MemberNumber = "TEST-OFI", FullName = "Oficial", Email = "oficial@test.local", Role = Roles.OficialCreditos, EmailVerified = true, CreatedAtUtc = Clock.UtcNow });
        Context.Accounts.AddRange(
            new Account { Id = AccountOne, MemberId = SocioOne, AccountNumber = "TEST-000001", Balance = 20_000m, Currency = "HNL", CreatedAtUtc = Clock.UtcNow },
            new Account { Id = AccountTwo, MemberId = SocioTwo, AccountNumber = "TEST-000002", Balance = 5_000m, Currency = "HNL", CreatedAtUtc = Clock.UtcNow });
        await Context.SaveChangesAsync();
        UnitOfWork = new UnitOfWork(Context);
    }

    public TransferService CreateTransferService() => new(
        new MemberRepository(Context), new AccountRepository(Context), new TransferRepository(Context),
        new MovementRepository(Context), UnitOfWork, Clock, DemoMode, Emails.Object, Notifications.Object,
        NullLogger<TransferService>.Instance);

    public LoanService CreateLoanService() => new(
        new MemberRepository(Context), new AccountRepository(Context), new LoanRepository(Context),
        new MovementRepository(Context), UnitOfWork, Clock, Notifications.Object);

    public async Task DisposeAsync()
    {
        await Context.DisposeAsync();
        await _connection.DisposeAsync();
    }
}
