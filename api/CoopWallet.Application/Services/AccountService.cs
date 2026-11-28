using CoopWallet.Application.Abstractions;
using CoopWallet.Application.Dto;
using CoopWallet.Domain;

namespace CoopWallet.Application.Services;

public sealed class AccountService(IAccountRepository accounts, IMovementRepository movements, IMemberRepository members) : IAccountService
{
    public async Task<AccountResponse> GetMyAccountAsync(Guid memberId, CancellationToken cancellationToken = default)
    {
        var account = await accounts.GetByMemberIdAsync(memberId, cancellationToken: cancellationToken) ??
            throw new AppException(404, "account_not_found", "No tienes una cuenta asociada.");
        var member = await members.GetByIdAsync(memberId, cancellationToken) ??
            throw new AppException(404, "member_not_found", "Socio no encontrado.");
        return new AccountResponse(account.Id, account.AccountNumber, account.Balance, account.Currency, member.FullName);
    }

    public async Task<PagedResult<MobileAccountResponse>> GetMyAccountsAsync(Guid memberId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        (pageNumber, pageSize) = InputGuard.Pagination(pageNumber, pageSize);
        var account = await accounts.GetByMemberIdAsync(memberId, cancellationToken: cancellationToken) ??
            throw new AppException(404, "account_not_found", "No tienes una cuenta asociada.");
        MobileAccountResponse[] items = pageNumber == 1
            ?
            [
                new MobileAccountResponse
                {
                    Id = account.AccountNumber,
                    NumeroCuenta = account.AccountNumber,
                    Saldo = account.Balance,
                    TipoCuenta = "Ahorros",
                    Moneda = "HNL",
                    AccountId = account.Id
                }
            ]
            : [];
        return new PagedResult<MobileAccountResponse>(items, pageNumber, pageSize, 1);
    }

    public async Task<PagedResult<MovementResponse>> GetMyMovementsAsync(Guid memberId, MovementQuery query, CancellationToken cancellationToken = default)
    {
        var account = await accounts.GetByMemberIdAsync(memberId, cancellationToken: cancellationToken) ??
            throw new AppException(404, "account_not_found", "No tienes una cuenta asociada.");
        InputGuard.Pagination(query.PageNumber, query.PageSize);
        ValidateDates(query.FromUtc, query.ToUtc);
        return await movements.GetForMemberAsync(memberId, query, cancellationToken);
    }

    public async Task<PagedResult<MovementResponse>> GetMyAccountMovementsAsync(Guid memberId, string accountIdOrNumber, MobileMovementQuery query, CancellationToken cancellationToken = default)
    {
        var account = await ResolveOwnedAccountAsync(memberId, accountIdOrNumber, cancellationToken);
        (query.PageNumber, query.PageSize) = InputGuard.Pagination(query.PageNumber, query.PageSize);
        var fromUtc = query.Desde ?? query.FromUtc;
        var toUtc = query.Hasta ?? query.ToUtc;
        ValidateDates(fromUtc, toUtc);
        return await movements.GetForAccountAsync(account.Id, new MovementQuery
        {
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            Type = query.Type,
            FromUtc = fromUtc,
            ToUtc = toUtc
        }, cancellationToken);
    }

    private async Task<Account> ResolveOwnedAccountAsync(Guid memberId, string accountIdOrNumber, CancellationToken cancellationToken)
    {
        var account = await accounts.GetByIdOrNumberAsync(accountIdOrNumber, cancellationToken);
        if (account is null || account.MemberId != memberId)
        {
            throw new AppException(404, "account_not_found", "Cuenta no encontrada o no pertenece al socio.");
        }

        return account;
    }

    public static void ValidateDates(DateTime? fromUtc, DateTime? toUtc)
    {
        if (fromUtc is not null && toUtc is not null && fromUtc > toUtc)
        {
            throw AppException.Validation("El rango de fechas es inválido.",
                new Dictionary<string, string[]> { ["fromUtc"] = ["fromUtc no puede ser mayor que toUtc."] });
        }
    }
}
