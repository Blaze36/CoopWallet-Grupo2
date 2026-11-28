using System.Data;
using System.Data.Common;
using CoopWallet.Application.Abstractions;
using CoopWallet.Domain;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CoopWallet.Infrastructure.Data;

public sealed class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConcurrencyConflictException("El registro fue modificado por otra operación.", exception);
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqliteException sqlite && IsConflict(sqlite))
        {
            throw new DuplicateKeyConflictException("Ya existe una operación con la misma clave.", exception);
        }
        catch (DbException exception) when (exception.InnerException is SqliteException { SqliteErrorCode: 5 or 6 })
        {
            throw new ConcurrencyConflictException("La base de datos está ocupada por otra operación.", exception);
        }
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (context.Database.CurrentTransaction is not null)
        {
            throw new InvalidOperationException("Ya existe una transacción activa.");
        }

        await context.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
    }

    public Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        var transaction = context.Database.CurrentTransaction ??
            throw new InvalidOperationException("No existe una transacción activa.");
        return transaction.CommitAsync(cancellationToken);
    }

    public Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        var transaction = context.Database.CurrentTransaction;
        return transaction?.RollbackAsync(cancellationToken) ?? Task.CompletedTask;
    }

    public void ClearTracking() => context.ChangeTracker.Clear();

    private static bool IsConflict(SqliteException exception) =>
        exception.SqliteExtendedErrorCode is 1555 or 2067;
}
