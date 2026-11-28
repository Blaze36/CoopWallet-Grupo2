using CoopWallet.Application;
using CoopWallet.Application.Dto;
using CoopWallet.Domain;
using CoopWallet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CoopWallet.Tests;

public sealed class TransferServiceTests : IAsyncLifetime
{
    private TestDatabase _database = null!;

    public async Task InitializeAsync()
    {
        _database = new TestDatabase();
        await _database.InitializeAsync();
    }

    private async Task<TransferOtpResponse> CreateOtp(decimal amount = 100m, Guid? memberId = null) =>
        await _database.CreateTransferService().CreateOtpAsync(memberId ?? TestDatabase.SocioOne,
            new CreateTransferOtpRequest { DestinationAccountNumber = "TEST-000002", Amount = amount, Description = "Prueba financiera" });

    private async Task<TransferReceiptResponse> Confirm(TransferOtpResponse otp, string key = "test-key", Guid? memberId = null) =>
        await _database.CreateTransferService().ConfirmAsync(memberId ?? TestDatabase.SocioOne, otp.TransferId, key,
            new ConfirmTransferRequest { Otp = otp.DemoOtp! });

    [Fact]
    public async Task Confirmation_debits_and_credits_atomically_and_records_both_movements()
    {
        var service = _database.CreateTransferService();
        var otp = await service.CreateOtpAsync(TestDatabase.SocioOne,
            new CreateTransferOtpRequest { DestinationAccountNumber = "TEST-000002", Amount = 1000m, Description = "Pago" });
        var receipt = await service.ConfirmAsync(TestDatabase.SocioOne, otp.TransferId, "atomic-key", new ConfirmTransferRequest { Otp = otp.DemoOtp! });
        Assert.Equal(19_000m, receipt.SourceBalanceAfter);
        Assert.Equal(6_000m, receipt.DestinationBalanceAfter);
        Assert.Equal(19_000m, (await _database.Context.Accounts.FindAsync(TestDatabase.AccountOne))!.Balance);
        Assert.Equal(6_000m, (await _database.Context.Accounts.FindAsync(TestDatabase.AccountTwo))!.Balance);
        var movements = await _database.Context.Movements.Where(x => x.TransferId == otp.TransferId).ToListAsync();
        Assert.Equal(2, movements.Count);
        Assert.Contains(movements, x => x.Type == MovementType.TransferDebit && x.BalanceAfter == 19_000m);
        Assert.Contains(movements, x => x.Type == MovementType.TransferCredit && x.BalanceAfter == 6_000m);
    }

    [Fact]
    public async Task Same_idempotency_key_returns_same_receipt_without_double_debit()
    {
        var otp = await CreateOtp();
        var first = await Confirm(otp, "repeat-key");
        var second = await Confirm(otp, "repeat-key");
        Assert.Equal(first.TransferId, second.TransferId);
        Assert.Equal(first.SourceBalanceAfter, second.SourceBalanceAfter);
        Assert.Equal(19_900m, (await _database.Context.Accounts.FindAsync(TestDatabase.AccountOne))!.Balance);
        Assert.Equal(2, await _database.Context.Movements.CountAsync(x => x.TransferId == otp.TransferId));
    }

    [Fact]
    public async Task Different_key_for_completed_transfer_is_rejected()
    {
        var otp = await CreateOtp();
        await Confirm(otp, "first-key");
        var exception = await Assert.ThrowsAsync<AppException>(() => Confirm(otp, "second-key"));
        Assert.Equal("transfer_already_completed", exception.Code);
        Assert.Equal(19_900m, (await _database.Context.Accounts.FindAsync(TestDatabase.AccountOne))!.Balance);
    }

    [Fact]
    public async Task Idempotency_key_cannot_be_reused_for_another_transfer()
    {
        var first = await CreateOtp();
        var second = await CreateOtp();
        await Confirm(first, "shared-key");
        var exception = await Assert.ThrowsAsync<AppException>(() => Confirm(second, "shared-key"));
        Assert.Equal("idempotency_key_reused", exception.Code);
        Assert.Equal(19_900m, (await _database.Context.Accounts.FindAsync(TestDatabase.AccountOne))!.Balance);
    }

    [Fact]
    public async Task Insufficient_balance_is_rejected_without_movements()
    {
        var account = await _database.Context.Accounts.FindAsync(TestDatabase.AccountOne);
        account!.Balance = 9_000m;
        await _database.Context.SaveChangesAsync();
        var otp = await CreateOtp(10_000m);
        var exception = await Assert.ThrowsAsync<AppException>(() => Confirm(otp));
        Assert.Equal("insufficient_balance", exception.Code);
        Assert.Equal(9_000m, (await _database.Context.Accounts.FindAsync(TestDatabase.AccountOne))!.Balance);
        Assert.Empty(await _database.Context.Movements.ToListAsync());
    }

    [Fact]
    public async Task Daily_limit_is_enforced_even_when_multiple_otps_are_pending()
    {
        var first = await CreateOtp(6_000m);
        var second = await CreateOtp(5_000m);
        await Confirm(first, "daily-one");
        var exception = await Assert.ThrowsAsync<AppException>(() => Confirm(second, "daily-two"));
        Assert.Equal("daily_limit_exceeded", exception.Code);
        Assert.Equal(14_000m, (await _database.Context.Accounts.FindAsync(TestDatabase.AccountOne))!.Balance);
        Assert.Equal(2, await _database.Context.Movements.CountAsync());
    }

    [Fact]
    public async Task Five_wrong_otp_attempts_fail_transfer()
    {
        var otp = await CreateOtp();
        var service = _database.CreateTransferService();
        for (var attempt = 0; attempt < TransferRules.MaximumOtpAttempts; attempt++)
        {
            var wrongCode = otp.DemoOtp == "000000" ? "111111" : "000000";
            var exception = await Assert.ThrowsAsync<AppException>(() =>
                service.ConfirmAsync(TestDatabase.SocioOne, otp.TransferId, "wrong-otp", new ConfirmTransferRequest { Otp = wrongCode }));
            Assert.Equal("invalid_otp", exception.Code);
        }

        var transfer = await _database.Context.Transfers.FindAsync(otp.TransferId);
        Assert.Equal(TransferStatus.Failed, transfer!.Status);
        Assert.Equal(TransferRules.MaximumOtpAttempts, transfer.OtpAttempts);
        Assert.Equal(20_000m, (await _database.Context.Accounts.FindAsync(TestDatabase.AccountOne))!.Balance);
    }

    [Fact]
    public async Task Expired_otp_cannot_be_confirmed()
    {
        var otp = await CreateOtp();
        var transfer = await _database.Context.Transfers.FindAsync(otp.TransferId);
        transfer!.OtpExpiresAtUtc = _database.Clock.UtcNow.AddMinutes(-1);
        await _database.Context.SaveChangesAsync();
        var exception = await Assert.ThrowsAsync<AppException>(() => Confirm(otp));
        Assert.Equal("otp_expired", exception.Code);
    }

    [Fact]
    public async Task Other_member_cannot_confirm_or_read_receipt()
    {
        var otp = await CreateOtp();
        var confirm = await Assert.ThrowsAsync<AppException>(() => Confirm(otp, memberId: TestDatabase.SocioTwo));
        Assert.Equal("transfer_not_found", confirm.Code);
        await Confirm(otp);
        var receipt = await Assert.ThrowsAsync<AppException>(() =>
            _database.CreateTransferService().GetReceiptAsync(TestDatabase.SocioTwo, otp.TransferId));
        Assert.Equal("receipt_not_found", receipt.Code);
    }

    [Fact]
    public async Task Blocked_destination_cannot_receive_transfer()
    {
        var destination = await _database.Context.Members.FindAsync(TestDatabase.SocioTwo);
        destination!.IsBlocked = true;
        await _database.Context.SaveChangesAsync();
        var exception = await Assert.ThrowsAsync<AppException>(() => CreateOtp());
        Assert.Equal("destination_unavailable", exception.Code);
    }

    [Fact]
    public async Task Receipt_preserves_historical_balances_after_later_transfer()
    {
        var first = await CreateOtp(100m);
        var receipt = await Confirm(first, "history-one");
        var second = await CreateOtp(200m);
        await Confirm(second, "history-two");
        var read = await _database.CreateTransferService().GetReceiptAsync(TestDatabase.SocioOne, first.TransferId);
        Assert.Equal(receipt.SourceBalanceAfter, read.SourceBalanceAfter);
        Assert.Equal(receipt.DestinationBalanceAfter, read.DestinationBalanceAfter);
    }

    [Fact]
    public async Task Concurrency_stamp_maps_stale_update_to_conflict()
    {
        var account = await _database.Context.Accounts.FindAsync(TestDatabase.AccountOne);
        account!.Balance = 100m;
        account.ConcurrencyStamp = Guid.NewGuid();
        var otherOptions = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_database.Connection).Options;
        await using var other = new AppDbContext(otherOptions);
        await other.Database.ExecuteSqlRawAsync("UPDATE Accounts SET Balance = 200, ConcurrencyStamp = {0} WHERE Id = {1}", Guid.NewGuid(), TestDatabase.AccountOne);
        await Assert.ThrowsAsync<ConcurrencyConflictException>(() => _database.UnitOfWork.SaveChangesAsync());
    }

    public async Task DisposeAsync() => await _database.DisposeAsync();
}
