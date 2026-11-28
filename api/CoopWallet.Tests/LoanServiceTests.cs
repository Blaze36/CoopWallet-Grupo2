using CoopWallet.Application;
using CoopWallet.Application.Dto;
using CoopWallet.Domain;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CoopWallet.Tests;

public sealed class LoanServiceTests : IAsyncLifetime
{
    private TestDatabase _database = null!;

    public async Task InitializeAsync()
    {
        _database = new TestDatabase();
        await _database.InitializeAsync();
    }

    [Fact]
    public async Task Personal_loan_uses_eighteen_percent_and_allows_thirty_six_months()
    {
        var result = await _database.CreateLoanService().SimulateAsync(new LoanSimulationQuery { Amount = 10_000m, TermMonths = 36, TipoPrestamo = LoanType.Personal });
        Assert.Equal(0.18m, result.TasaInteresAnual);
        Assert.Equal(36, result.PlazoMeses);
        Assert.Equal(0m, result.Comisiones);
        Assert.True(result.CuotaMensual > 0m);
        Assert.Equal(result.Monto + result.TotalIntereses, result.CostoTotal, 2);
        Assert.Equal(36, result.Schedule.Count);
        Assert.Contains("prototipo", result.Aviso, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Consumption_loan_uses_fifteen_percent_and_allows_twenty_four_months()
    {
        var result = await _database.CreateLoanService().SimulateAsync(new LoanSimulationQuery { Amount = 10_000m, TermMonths = 24, TipoPrestamo = LoanType.Consumo });
        Assert.Equal(0.15m, result.TasaInteresAnual);
        Assert.Equal(24, result.PlazoMeses);
        Assert.Equal(0m, result.Comisiones);
        Assert.Equal(result.Monto + result.TotalIntereses, result.CostoTotal, 2);
    }

    [Theory]
    [InlineData(LoanType.Personal, 5)]
    [InlineData(LoanType.Personal, 37)]
    [InlineData(LoanType.Consumo, 5)]
    [InlineData(LoanType.Consumo, 25)]
    public async Task Invalid_terms_are_rejected(LoanType type, int termMonths)
    {
        var exception = await Assert.ThrowsAsync<AppException>(() =>
            _database.CreateLoanService().SimulateAsync(new LoanSimulationQuery { Amount = 5_000m, TermMonths = termMonths, TipoPrestamo = type }));
        Assert.Equal("validation_error", exception.Code);
    }

    [Fact]
    public async Task Socio_cannot_review_loan_applications()
    {
        var loan = await AddPendingLoan();
        var exception = await Assert.ThrowsAsync<AppException>(() =>
            _database.CreateLoanService().ReviewAsync(TestDatabase.SocioOne, loan.Id, new LoanDecisionRequest { Approved = true, Comment = "No autorizado" }));
        Assert.Equal("forbidden", exception.Code);
        Assert.Equal(LoanStatus.Pending, loan.Status);
    }

    [Fact]
    public async Task Officer_approval_disburses_once_and_records_movement()
    {
        var loan = await AddPendingLoan(5_000m);
        var result = await _database.CreateLoanService().ReviewAsync(TestDatabase.Official, loan.Id,
            new LoanDecisionRequest { Approved = true, Comment = "Solicitud viable" });
        Assert.Equal(LoanStatus.Approved, result.Status);
        Assert.Equal("Solicitud viable", result.OfficerComment);
        Assert.Equal(0.18m, result.AnnualInterestRate);
        Assert.Equal(0m, result.Comisiones);
        Assert.Equal(25_000m, (await _database.Context.Accounts.FindAsync(TestDatabase.AccountOne))!.Balance);
        Assert.Single(await _database.Context.Movements.Where(x => x.Type == MovementType.LoanDisbursement).ToListAsync());
        var second = await Assert.ThrowsAsync<AppException>(() =>
            _database.CreateLoanService().ReviewAsync(TestDatabase.Official, loan.Id, new LoanDecisionRequest { Approved = true, Comment = "Segunda revisión" }));
        Assert.Equal("loan_already_reviewed", second.Code);
    }

    [Fact]
    public async Task Rejection_requires_comment_and_does_not_change_balance()
    {
        var loan = await AddPendingLoan();
        var missing = await Assert.ThrowsAsync<AppException>(() =>
            _database.CreateLoanService().ReviewAsync(TestDatabase.Official, loan.Id, new LoanDecisionRequest { Approved = false, Comment = "" }));
        Assert.Equal("validation_error", missing.Code);
        var result = await _database.CreateLoanService().ReviewAsync(TestDatabase.Official, loan.Id,
            new LoanDecisionRequest { Approved = false, Comment = "Capacidad de pago insuficiente" });
        Assert.Equal(LoanStatus.Rejected, result.Status);
        Assert.Equal(20_000m, (await _database.Context.Accounts.FindAsync(TestDatabase.AccountOne))!.Balance);
        Assert.Empty(await _database.Context.Movements.ToListAsync());
    }

    [Fact]
    public async Task Application_snapshots_simulation_rate_payment_and_total_cost()
    {
        var result = await _database.CreateLoanService().ApplyAsync(TestDatabase.SocioOne,
            new CreateLoanRequest { Amount = 10_000m, TermMonths = 12, TipoPrestamo = LoanType.Consumo, Purpose = "Electrodoméstico" });
        Assert.Equal(LoanType.Consumo, result.TipoPrestamo);
        Assert.Equal(0.15m, result.AnnualInterestRate);
        Assert.Equal(result.MonthlyPayment, result.CuotaMensual);
        Assert.True(result.CostoTotal > result.Amount);
        Assert.Equal(0m, result.Comisiones);
    }

    private async Task<LoanApplication> AddPendingLoan(decimal amount = 5_000m)
    {
        var loan = new LoanApplication
        {
            MemberId = TestDatabase.SocioOne,
            Amount = amount,
            TermMonths = 12,
            LoanType = LoanType.Personal,
            AnnualInterestRate = 0.18m,
            MonthlyPayment = 458.31m,
            TotalPayment = 5_499.72m,
            Purpose = "Prueba",
            Status = LoanStatus.Pending,
            CreatedAtUtc = _database.Clock.UtcNow
        };
        _database.Context.LoanApplications.Add(loan);
        await _database.Context.SaveChangesAsync();
        return loan;
    }

    public async Task DisposeAsync() => await _database.DisposeAsync();
}
