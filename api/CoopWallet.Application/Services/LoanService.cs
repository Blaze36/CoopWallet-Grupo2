using CoopWallet.Application.Abstractions;
using CoopWallet.Application.Dto;
using CoopWallet.Domain;

namespace CoopWallet.Application.Services;

public sealed class LoanService(
    IMemberRepository members,
    IAccountRepository accounts,
    ILoanRepository loans,
    IMovementRepository movements,
    IUnitOfWork unitOfWork,
    IClock clock,
    INotificationService notifications) : ILoanService
{
    private const string PrototypeNotice = "Simulación de prototipo académico. No constituye una oferta, aprobación ni servicio real de préstamo.";

    public Task<LoanSimulationResponse> SimulateAsync(LoanSimulationQuery query, CancellationToken cancellationToken = default)
    {
        ValidateLoan(query.Amount, query.TermMonths, query.TipoPrestamo);
        return Task.FromResult(CalculateSimulation(query.Amount, query.TermMonths, query.TipoPrestamo));
    }

    public async Task<LoanApplicationResponse> ApplyAsync(Guid memberId, CreateLoanRequest request, CancellationToken cancellationToken = default)
    {
        var member = await members.GetByIdAsync(memberId, cancellationToken) ??
            throw new AppException(401, "unauthorized", "Sesión inválida.");
        if (member.Role != Roles.Socio)
        {
            throw new AppException(403, "forbidden", "Solo los socios pueden solicitar préstamos.");
        }

        var amount = request.Monto != 0m ? request.Monto : request.Amount;
        var termMonths = request.Meses != 0 ? request.Meses : request.TermMonths != 0 ? request.TermMonths : 12;
        var loanType = ResolveLoanType(request.Tipo, request.TipoPrestamo);
        ValidateLoan(amount, termMonths, loanType);
        var requestedPurpose = string.IsNullOrWhiteSpace(request.Proposito) ? request.Purpose : request.Proposito;
        var purpose = string.IsNullOrWhiteSpace(requestedPurpose)
            ? loanType == LoanType.Consumo ? "Compra de consumo" : "Préstamo personal"
            : InputGuard.RequireText(requestedPurpose, 3, 300, "purpose", "El propósito");
        var simulation = CalculateSimulation(amount, termMonths, loanType);
        var loan = new LoanApplication
        {
            MemberId = memberId,
            Amount = amount,
            TermMonths = termMonths,
            LoanType = loanType,
            AnnualInterestRate = simulation.TasaInteresAnual,
            MonthlyPayment = simulation.CuotaMensual,
            TotalPayment = simulation.CostoTotal,
            Purpose = purpose,
            Status = LoanStatus.Pending,
            CreatedAtUtc = clock.UtcNow
        };
        await loans.AddAsync(loan, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await notifications.CreateAsync(memberId, "Solicitud de préstamo recibida",
            $"Tu solicitud por HNL {amount:N2} está pendiente de revisión.", NotificationKind.Loan, loan.Id, cancellationToken);
        return Map(loan, member);
    }

    public async Task<PagedResult<LoanApplicationResponse>> GetMineAsync(Guid memberId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        (pageNumber, pageSize) = InputGuard.Pagination(pageNumber, pageSize);
        var result = await loans.GetForMemberAsync(memberId, pageNumber, pageSize, cancellationToken);
        return new PagedResult<LoanApplicationResponse>(result.Items.Select(x => Map(x, x.Member)).ToArray(),
            result.PageNumber, result.PageSize, result.TotalItems);
    }

    public async Task<PagedResult<LoanApplicationResponse>> GetPendingAsync(Guid actorMemberId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        await RequireCreditStaffAsync(actorMemberId, cancellationToken);
        (pageNumber, pageSize) = InputGuard.Pagination(pageNumber, pageSize);
        var result = await loans.GetByStatusAsync(LoanStatus.Pending, pageNumber, pageSize, cancellationToken);
        return new PagedResult<LoanApplicationResponse>(result.Items.Select(x => Map(x, x.Member)).ToArray(),
            result.PageNumber, result.PageSize, result.TotalItems);
    }

    public async Task<LoanApplicationResponse> ReviewAsync(Guid actorMemberId, Guid loanId, LoanDecisionRequest request, CancellationToken cancellationToken = default)
    {
        var actor = await RequireCreditStaffAsync(actorMemberId, cancellationToken);
        var comment = InputGuard.RequireText(request.Comment, 3, 500, "comment", "El comentario");
        var loan = await loans.GetByIdAsync(loanId, tracking: true, cancellationToken: cancellationToken) ??
            throw new AppException(404, "loan_not_found", "Solicitud de préstamo no encontrada.");
        if (loan.Status != LoanStatus.Pending)
        {
            throw new AppException(409, "loan_already_reviewed", "La solicitud ya fue revisada.");
        }

        var transactionStarted = false;
        try
        {
            if (request.Approved)
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);
                transactionStarted = true;
                var account = await accounts.GetByMemberIdAsync(loan.MemberId, tracking: true, cancellationToken: cancellationToken) ??
                    throw new AppException(422, "account_required", "El socio no tiene una cuenta para recibir el desembolso.");
                account.Balance = decimal.Round(account.Balance + loan.Amount, 2);
                account.ConcurrencyStamp = Guid.NewGuid();
                await movements.AddAsync(new Movement
                {
                    AccountId = account.Id,
                    Type = MovementType.LoanDisbursement,
                    Amount = loan.Amount,
                    BalanceAfter = account.Balance,
                    Description = $"Desembolso de préstamo {loan.Id:N}",
                    OccurredAtUtc = clock.UtcNow
                }, cancellationToken);
            }

            loan.Status = request.Approved ? LoanStatus.Approved : LoanStatus.Rejected;
            loan.OfficerComment = comment;
            loan.ReviewedByMemberId = actor.Id;
            loan.ReviewedAtUtc = clock.UtcNow;
            await unitOfWork.SaveChangesAsync(cancellationToken);
            if (transactionStarted)
            {
                await unitOfWork.CommitTransactionAsync(cancellationToken);
                transactionStarted = false;
            }
        }
        catch (ConcurrencyConflictException)
        {
            if (transactionStarted)
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                unitOfWork.ClearTracking();
            }

            throw new AppException(409, "concurrency_conflict", "La cuenta cambió durante el desembolso. Intenta nuevamente.");
        }
        catch (Exception)
        {
            if (transactionStarted)
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                unitOfWork.ClearTracking();
            }

            throw;
        }

        await notifications.CreateAsync(loan.MemberId, request.Approved ? "Préstamo aprobado" : "Solicitud rechazada",
            $"HNL {loan.Amount:N2}: {comment}", NotificationKind.Loan, loan.Id, cancellationToken);
        return Map(loan, loan.Member);
    }

    private static LoanType ResolveLoanType(string? tipo, LoanType fallback)
    {
        if (string.IsNullOrWhiteSpace(tipo))
        {
            return fallback;
        }

        if (Enum.TryParse<LoanType>(tipo.Trim(), ignoreCase: true, out var parsed) && Enum.IsDefined(parsed))
        {
            return parsed;
        }

        throw AppException.Validation("Tipo de préstamo inválido.",
            new Dictionary<string, string[]> { ["tipo"] = ["Valores permitidos: personal o consumo."] });
    }

    private static void ValidateLoan(decimal amount, int termMonths, LoanType loanType)
    {
        InputGuard.RequireMoney(amount, LoanRules.MinimumAmount, LoanRules.MaximumAmount, "amount");
        if (!Enum.IsDefined(loanType))
        {
            throw AppException.Validation("Tipo de préstamo inválido.",
                new Dictionary<string, string[]> { ["tipoPrestamo"] = ["Valores permitidos: personal o consumo."] });
        }

        var maximum = LoanRules.MaximumTermMonths(loanType);
        if (termMonths < LoanRules.PersonalMinimumTermMonths || termMonths > maximum)
        {
            var label = loanType == LoanType.Consumo ? "consumo (6-24 meses)" : "personal (6-36 meses)";
            throw AppException.Validation($"El plazo para préstamo de {label}.",
                new Dictionary<string, string[]> { ["termMonths"] = [$"Plazo inválido para {loanType}."] });
        }
    }

    private static LoanSimulationResponse CalculateSimulation(decimal principal, int termMonths, LoanType loanType)
    {
        var annualRate = LoanRules.AnnualInterestRate(loanType);
        var monthlyRate = annualRate / 12m;
        var payment = monthlyRate == 0m
            ? decimal.Round(principal / termMonths, 2)
            : decimal.Round(principal * monthlyRate / (1m - (decimal)Math.Pow(1.0 + (double)monthlyRate, -termMonths)), 2);
        var balance = principal;
        decimal totalInterest = 0m;
        decimal totalPayment = 0m;
        var schedule = new List<AmortizationRow>(termMonths);
        for (var month = 1; month <= termMonths; month++)
        {
            var interest = decimal.Round(balance * monthlyRate, 2);
            var principalPart = month == termMonths ? balance : decimal.Round(payment - interest, 2);
            var actualPayment = principalPart + interest;
            balance = decimal.Round(balance - principalPart, 2);
            if (month == termMonths && balance != 0m)
            {
                principalPart += balance;
                actualPayment += balance;
                balance = 0m;
            }

            totalInterest += interest;
            totalPayment += actualPayment;
            schedule.Add(new AmortizationRow(month, actualPayment, principalPart, interest, balance));
        }

        return new LoanSimulationResponse
        {
            Monto = principal,
            TipoPrestamo = loanType,
            PlazoMeses = termMonths,
            TasaInteresAnual = annualRate,
            Comisiones = LoanRules.Fees,
            CuotaMensual = payment,
            CostoTotal = decimal.Round(totalPayment + LoanRules.Fees, 2),
            TotalIntereses = decimal.Round(totalInterest, 2),
            Schedule = schedule,
            Aviso = PrototypeNotice
        };
    }

    private async Task<Member> RequireCreditStaffAsync(Guid actorMemberId, CancellationToken cancellationToken)
    {
        var actor = await members.GetByIdAsync(actorMemberId, cancellationToken) ??
            throw new AppException(401, "unauthorized", "Sesión inválida.");
        if (actor.Role is not (Roles.OficialCreditos or Roles.Administrador))
        {
            throw new AppException(403, "forbidden", "Se requiere rol OficialCreditos o Administrador.");
        }

        return actor;
    }

    private static LoanApplicationResponse Map(LoanApplication loan, Member member) => new()
    {
        Id = loan.Id,
        MemberId = loan.MemberId,
        MemberNumber = member.MemberNumber,
        MemberName = member.FullName,
        Amount = loan.Amount,
        TermMonths = loan.TermMonths,
        TipoPrestamo = loan.LoanType,
        AnnualInterestRate = loan.AnnualInterestRate,
        MonthlyPayment = loan.MonthlyPayment,
        CuotaMensual = loan.MonthlyPayment,
        CostoTotal = loan.TotalPayment,
        Comisiones = LoanRules.Fees,
        Purpose = loan.Purpose,
        Status = loan.Status,
        OfficerComment = loan.OfficerComment,
        ReviewedAtUtc = loan.ReviewedAtUtc,
        CreatedAtUtc = loan.CreatedAtUtc
    };
}
