using System.Text.Json;
using CoopWallet.Application.Abstractions;
using CoopWallet.Application.Dto;
using CoopWallet.Domain;
using Microsoft.Extensions.Logging;

namespace CoopWallet.Application.Services;

public sealed class TransferService(
    IMemberRepository members,
    IAccountRepository accounts,
    ITransferRepository transfers,
    IMovementRepository movements,
    IUnitOfWork unitOfWork,
    IClock clock,
    IDemoMode demoMode,
    IEmailSender emailSender,
    INotificationService notifications,
    ILogger<TransferService> logger) : ITransferService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<TransferOtpResponse> CreateOtpAsync(Guid memberId, CreateTransferOtpRequest request, CancellationToken cancellationToken = default)
    {
        var member = await members.GetByIdAsync(memberId, cancellationToken) ??
            throw new AppException(401, "unauthorized", "Sesión inválida.");
        RequireSocio(member);
        var amount = request.Monto != 0m ? request.Monto : request.Amount;
        InputGuard.RequireMoney(amount, TransferRules.MinimumAmount, TransferRules.MaximumAmount, "amount");
        var description = InputGuard.RequireText(request.Description, 0, 250, "description", "La descripción");
        if (description.Length == 0)
        {
            description = "Transferencia entre cuentas";
        }

        var source = await accounts.GetByMemberIdAsync(memberId, cancellationToken: cancellationToken) ??
            throw new AppException(404, "account_not_found", "No tienes una cuenta de origen.");
        if (!string.IsNullOrWhiteSpace(request.CuentaOrigenId))
        {
            var requestedSource = await ResolveAccountAsync(request.CuentaOrigenId, cancellationToken) ??
                throw new AppException(404, "source_account_not_found", "La cuenta de origen no existe.");
            if (requestedSource.Id != source.Id || requestedSource.MemberId != memberId)
            {
                throw new AppException(403, "source_account_forbidden", "La cuenta de origen no pertenece al socio.");
            }
        }

        var destinationValue = !string.IsNullOrWhiteSpace(request.CuentaDestinoId)
            ? request.CuentaDestinoId
            : request.DestinationAccountNumber;
        var destination = await ResolveAccountAsync(destinationValue, cancellationToken) ??
            throw new AppException(404, "destination_not_found", "La cuenta de destino no existe.");
        if (destination.Id == source.Id)
        {
            throw AppException.Validation("No puedes transferir a tu propia cuenta.",
                new Dictionary<string, string[]> { ["destinationAccountNumber"] = ["La cuenta de destino debe ser diferente."] });
        }

        var destinationMember = await members.GetByIdAsync(destination.MemberId, cancellationToken);
        if (destinationMember is null || destinationMember.IsBlocked)
        {
            throw new AppException(422, "destination_unavailable", "La cuenta de destino no está disponible.");
        }

        await EnforceDailyLimitAsync(source.Id, amount, cancellationToken);
        var now = clock.UtcNow;
        var code = SecurityHash.NewCode();
        var transfer = new Transfer
        {
            SenderMemberId = memberId,
            SourceAccountId = source.Id,
            DestinationAccountId = destination.Id,
            Amount = amount,
            Description = description,
            Status = TransferStatus.PendingOtp,
            OtpHash = SecurityHash.Code(string.Empty, code),
            OtpExpiresAtUtc = now.Add(TransferRules.OtpLifetime),
            CreatedAtUtc = now
        };
        transfer.OtpHash = SecurityHash.Code(transfer.Id.ToString(), code);
        await transfers.AddAsync(transfer, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (demoMode.Enabled)
        {
            logger.LogWarning("DemoMode activo: OTP de transferencia {TransferId} expuesto al socio {MemberId}.", transfer.Id, memberId);
            await notifications.CreateAsync(memberId, "Confirma tu transferencia",
                $"Código de demostración: {code}. Transferencia {transfer.Id:N}. Vence en 5 minutos.",
                NotificationKind.Transfer, transfer.Id, cancellationToken);
            return new TransferOtpResponse(transfer.Id, destination.AccountNumber, amount, transfer.OtpExpiresAtUtc, code)
            {
                CuentaOrigenId = source.AccountNumber,
                CuentaDestinoId = destination.AccountNumber,
                Monto = amount
            };
        }

        await emailSender.SendAsync(member.Email, "Confirma tu transferencia",
            $"<p>Confirma la transferencia de <strong>HNL {amount:N2}</strong> con el código <strong>{code}</strong>. Vence en 5 minutos.</p>",
            cancellationToken);
        await notifications.CreateAsync(memberId, "Confirma tu transferencia",
            "Se generó un código de confirmación. Revisa tu correo si SMTP está configurado.",
            NotificationKind.Transfer, transfer.Id, cancellationToken);
        return new TransferOtpResponse(transfer.Id, destination.AccountNumber, amount, transfer.OtpExpiresAtUtc, null)
        {
            CuentaOrigenId = source.AccountNumber,
            CuentaDestinoId = destination.AccountNumber,
            Monto = amount
        };
    }

    public async Task<TransferReceiptResponse> ConfirmAsync(Guid memberId, Guid transferId, string? idempotencyKey, ConfirmTransferRequest request, CancellationToken cancellationToken = default)
    {
        var key = InputGuard.RequireIdempotencyKey(idempotencyKey);
        var existing = await transfers.GetByIdempotencyKeyAsync(memberId, key, cancellationToken: cancellationToken);
        if (existing is not null)
        {
            if (existing.TransferId != transferId)
            {
                throw new AppException(409, "idempotency_key_reused", "La clave de idempotencia ya se usó para otra transferencia.");
            }

            return JsonSerializer.Deserialize<TransferReceiptResponse>(existing.ResponseJson, JsonOptions) ??
                throw new AppException(409, "idempotency_record_invalid", "El comprobante idempotente no se pudo leer.");
        }

        var member = await members.GetByIdAsync(memberId, cancellationToken) ??
            throw new AppException(401, "unauthorized", "Sesión inválida.");
        RequireSocio(member);
        var pending = await transfers.GetByIdAsync(transferId, tracking: true, cancellationToken: cancellationToken) ??
            throw new AppException(404, "transfer_not_found", "Transferencia no encontrada.");
        if (pending.SenderMemberId != memberId)
        {
            throw new AppException(404, "transfer_not_found", "Transferencia no encontrada.");
        }

        if (pending.Status == TransferStatus.Completed)
        {
            throw new AppException(409, "transfer_already_completed", "La transferencia ya fue confirmada.");
        }

        if (pending.Status == TransferStatus.Failed || pending.OtpExpiresAtUtc <= clock.UtcNow)
        {
            pending.Status = TransferStatus.Failed;
            await unitOfWork.SaveChangesAsync(cancellationToken);
            throw new AppException(409, "otp_expired", "El OTP venció o la transferencia ya no está pendiente.");
        }

        if (!SecurityHash.FixedTimeEquals(pending.OtpHash, SecurityHash.Code(transferId.ToString(), request.Otp)))
        {
            pending.OtpAttempts++;
            if (pending.OtpAttempts >= TransferRules.MaximumOtpAttempts)
            {
                pending.Status = TransferStatus.Failed;
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);
            throw new AppException(401, "invalid_otp", "OTP inválido.");
        }

        for (var attempt = 1; attempt <= TransferRules.MaximumConcurrencyRetries; attempt++)
        {
            try
            {
                return await ExecuteConfirmedTransferAsync(memberId, transferId, key, cancellationToken);
            }
            catch (ConcurrencyConflictException)
            {
                if (attempt == TransferRules.MaximumConcurrencyRetries)
                {
                    throw new AppException(409, "concurrency_conflict", "La cuenta cambió durante la operación. Intenta nuevamente.");
                }
            }
            catch (DuplicateKeyConflictException)
            {
                var duplicate = await transfers.GetByIdempotencyKeyAsync(memberId, key, cancellationToken: cancellationToken);
                if (duplicate is not null && duplicate.TransferId == transferId)
                {
                    return JsonSerializer.Deserialize<TransferReceiptResponse>(duplicate.ResponseJson, JsonOptions) ??
                        throw new AppException(409, "idempotency_record_invalid", "El comprobante idempotente no se pudo leer.");
                }

                if (attempt == TransferRules.MaximumConcurrencyRetries)
                {
                    throw new AppException(409, "concurrency_conflict", "La cuenta cambió durante la operación. Intenta nuevamente.");
                }
            }

            await Task.Delay(TimeSpan.FromMilliseconds(20 * attempt), cancellationToken);
        }

        throw new AppException(409, "concurrency_conflict", "La operación no pudo completarse.");
    }

    public async Task<TransferReceiptResponse> ConfirmMobileAsync(Guid memberId, string? idempotencyKey, MobileTransferRequest request, CancellationToken cancellationToken = default)
    {
        var key = InputGuard.RequireIdempotencyKey(idempotencyKey);
        if (!string.IsNullOrWhiteSpace(request.IdempotencyKey) && !string.Equals(request.IdempotencyKey.Trim(), key, StringComparison.Ordinal))
        {
            throw AppException.Validation("El idempotencyKey del cuerpo debe coincidir con el encabezado Idempotency-Key.",
                new Dictionary<string, string[]> { ["idempotencyKey"] = ["Las claves de idempotencia no coinciden."] });
        }

        var member = await members.GetByIdAsync(memberId, cancellationToken) ??
            throw new AppException(401, "unauthorized", "Sesión inválida.");
        RequireSocio(member);
        InputGuard.RequireMoney(request.Monto, TransferRules.MinimumAmount, TransferRules.MaximumAmount, "monto");
        var source = await ResolveAccountAsync(request.CuentaOrigenId, cancellationToken) ??
            throw new AppException(404, "source_account_not_found", "La cuenta de origen no existe.");
        if (source.MemberId != memberId)
        {
            throw new AppException(403, "source_account_forbidden", "La cuenta de origen no pertenece al socio.");
        }

        var destination = await ResolveAccountAsync(request.CuentaDestinoId, cancellationToken) ??
            throw new AppException(404, "destination_not_found", "La cuenta de destino no existe.");
        if (source.Id == destination.Id)
        {
            throw AppException.Validation("No puedes transferir a tu propia cuenta.",
                new Dictionary<string, string[]> { ["cuentaDestinoId"] = ["La cuenta de destino debe ser diferente."] });
        }

        var existing = await transfers.GetByIdempotencyKeyAsync(memberId, key, cancellationToken: cancellationToken);
        if (existing is not null)
        {
            var completed = await transfers.GetByIdAsync(existing.TransferId, cancellationToken: cancellationToken);
            if (completed is null || completed.SourceAccountId != source.Id || completed.DestinationAccountId != destination.Id || completed.Amount != request.Monto)
            {
                throw new AppException(409, "idempotency_key_reused", "La clave de idempotencia ya se usó para otra transferencia.");
            }

            return JsonSerializer.Deserialize<TransferReceiptResponse>(existing.ResponseJson, JsonOptions) ??
                throw new AppException(409, "idempotency_record_invalid", "El comprobante idempotente no se pudo leer.");
        }

        Transfer? transfer;
        if (request.TransferId.HasValue)
        {
            transfer = await transfers.GetByIdAsync(request.TransferId.Value, cancellationToken: cancellationToken);
        }
        else
        {
            transfer = await transfers.GetLatestPendingMatchingAsync(memberId, source.Id, destination.Id, request.Monto, clock.UtcNow, cancellationToken);
        }

        if (transfer is null || transfer.SenderMemberId != memberId || transfer.SourceAccountId != source.Id ||
            transfer.DestinationAccountId != destination.Id || transfer.Amount != request.Monto)
        {
            throw new AppException(404, "pending_transfer_not_found", "No hay una transferencia OTP pendiente que coincida con los datos enviados.");
        }

        return await ConfirmAsync(memberId, transfer.Id, key, new ConfirmTransferRequest { Otp = request.Otp }, cancellationToken);
    }

    private Task<Account?> ResolveAccountAsync(string accountIdOrNumber, CancellationToken cancellationToken) =>
        accounts.GetByIdOrNumberAsync(accountIdOrNumber, cancellationToken);

    private async Task<TransferReceiptResponse> ExecuteConfirmedTransferAsync(Guid memberId, Guid transferId, string key, CancellationToken cancellationToken)
    {
        TransferReceiptResponse receipt;
        var transactionStarted = false;
        try
        {
            await unitOfWork.BeginTransactionAsync(cancellationToken);
            transactionStarted = true;
            var transfer = await transfers.GetByIdAsync(transferId, tracking: true, cancellationToken: cancellationToken) ??
                throw new AppException(404, "transfer_not_found", "Transferencia no encontrada.");
            if (transfer.Status != TransferStatus.PendingOtp || transfer.OtpExpiresAtUtc <= clock.UtcNow)
            {
                throw new AppException(409, "otp_expired", "El OTP venció o la transferencia ya no está pendiente.");
            }

            var source = await accounts.GetByIdAsync(transfer.SourceAccountId, tracking: true, cancellationToken: cancellationToken) ??
                throw new AppException(404, "account_not_found", "La cuenta de origen no existe.");
            var destination = await accounts.GetByIdAsync(transfer.DestinationAccountId, tracking: true, cancellationToken: cancellationToken) ??
                throw new AppException(404, "account_not_found", "La cuenta de destino no existe.");
            if (source.MemberId != memberId || destination.Id == source.Id)
            {
                throw new AppException(409, "invalid_transfer", "La transferencia ya no es válida.");
            }

            var destinationMember = await members.GetByIdAsync(destination.MemberId, cancellationToken);
            if (destinationMember is null || destinationMember.IsBlocked)
            {
                throw new AppException(422, "destination_unavailable", "La cuenta de destino no está disponible.");
            }

            if (source.Balance < transfer.Amount)
            {
                throw new AppException(422, "insufficient_balance", "Saldo insuficiente para la transferencia.");
            }

            await EnforceDailyLimitAsync(source.Id, transfer.Amount, cancellationToken);
            var now = clock.UtcNow;
            var sourceBalance = decimal.Round(source.Balance - transfer.Amount, 2);
            var destinationBalance = decimal.Round(destination.Balance + transfer.Amount, 2);
            source.Balance = sourceBalance;
            destination.Balance = destinationBalance;
            source.ConcurrencyStamp = Guid.NewGuid();
            destination.ConcurrencyStamp = Guid.NewGuid();
            transfer.Status = TransferStatus.Completed;
            transfer.ConfirmedAtUtc = now;
            transfer.SourceBalanceAfter = sourceBalance;
            transfer.DestinationBalanceAfter = destinationBalance;
            transfer.IdempotencyKey = key;
            receipt = new TransferReceiptResponse
            {
                TransferId = transfer.Id,
                Reference = CreateReference(now, transfer.Id),
                ConfirmedAtUtc = now,
                SourceAccountNumber = source.AccountNumber,
                DestinationAccountNumber = destination.AccountNumber,
                Amount = transfer.Amount,
                Description = transfer.Description,
                SourceBalanceAfter = sourceBalance,
                DestinationBalanceAfter = destinationBalance
            };
            await movements.AddAsync(new Movement
            {
                AccountId = source.Id,
                TransferId = transfer.Id,
                Type = MovementType.TransferDebit,
                Amount = transfer.Amount,
                BalanceAfter = sourceBalance,
                Description = $"Transferencia a {destination.AccountNumber}: {transfer.Description}",
                OccurredAtUtc = now
            }, cancellationToken);
            await movements.AddAsync(new Movement
            {
                AccountId = destination.Id,
                TransferId = transfer.Id,
                Type = MovementType.TransferCredit,
                Amount = transfer.Amount,
                BalanceAfter = destinationBalance,
                Description = $"Transferencia de {source.AccountNumber}: {transfer.Description}",
                OccurredAtUtc = now
            }, cancellationToken);
            await transfers.AddIdempotencyRecordAsync(new IdempotencyRecord
            {
                MemberId = memberId,
                Key = key,
                TransferId = transfer.Id,
                ResponseJson = JsonSerializer.Serialize(receipt, JsonOptions),
                CreatedAtUtc = now
            }, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            await unitOfWork.CommitTransactionAsync(cancellationToken);
            transactionStarted = false;
            await notifications.CreateAsync(memberId, "Transferencia completada",
                $"Enviaste HNL {transfer.Amount:N2} a {destination.AccountNumber}. Referencia {receipt.Reference}.",
                NotificationKind.Transfer, transfer.Id, cancellationToken);
            await notifications.CreateAsync(destination.MemberId, "Transferencia recibida",
                $"Recibiste HNL {transfer.Amount:N2} de {source.AccountNumber}.",
                NotificationKind.Transfer, transfer.Id, cancellationToken);
            return receipt;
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
    }

    public async Task<TransferReceiptResponse> GetReceiptAsync(Guid memberId, Guid transferId, CancellationToken cancellationToken = default)
    {
        var transfer = await transfers.GetByIdAsync(transferId, cancellationToken: cancellationToken) ??
            throw new AppException(404, "transfer_not_found", "Transferencia no encontrada.");
        if (transfer.SenderMemberId != memberId || transfer.Status != TransferStatus.Completed || transfer.ConfirmedAtUtc is null)
        {
            throw new AppException(404, "receipt_not_found", "Comprobante no disponible.");
        }

        var source = await accounts.GetByIdAsync(transfer.SourceAccountId, cancellationToken: cancellationToken) ??
            throw new AppException(404, "account_not_found", "Cuenta no encontrada.");
        var destination = await accounts.GetByIdAsync(transfer.DestinationAccountId, cancellationToken: cancellationToken) ??
            throw new AppException(404, "account_not_found", "Cuenta no encontrada.");
        return new TransferReceiptResponse
        {
            TransferId = transfer.Id,
            Reference = CreateReference(transfer.ConfirmedAtUtc.Value, transfer.Id),
            ConfirmedAtUtc = transfer.ConfirmedAtUtc.Value,
            SourceAccountNumber = source.AccountNumber,
            DestinationAccountNumber = destination.AccountNumber,
            Amount = transfer.Amount,
            Description = transfer.Description,
            SourceBalanceAfter = transfer.SourceBalanceAfter ?? source.Balance,
            DestinationBalanceAfter = transfer.DestinationBalanceAfter ?? destination.Balance
        };
    }

    private async Task EnforceDailyLimitAsync(Guid accountId, decimal incomingAmount, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var start = now.Date;
        var completed = await transfers.GetCompletedDailyTotalAsync(accountId, start, start.AddDays(1), cancellationToken);
        if (completed + incomingAmount > TransferRules.DailyLimit)
        {
            throw new AppException(422, "daily_limit_exceeded", $"El límite diario de transferencias es HNL {TransferRules.DailyLimit:N2}.");
        }
    }

    private static string CreateReference(DateTime confirmedAtUtc, Guid transferId) =>
        $"CW-{confirmedAtUtc:yyyyMMdd}-{transferId.ToString("N")[..8].ToUpperInvariant()}";

    private static void RequireSocio(Member member)
    {
        if (member.Role != Roles.Socio)
        {
            throw new AppException(403, "forbidden", "Solo los socios pueden realizar transferencias.");
        }
    }
}
