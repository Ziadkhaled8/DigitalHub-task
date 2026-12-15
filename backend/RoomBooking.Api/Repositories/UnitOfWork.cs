using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using RoomBooking.Api.Data;

namespace RoomBooking.Api.Repositories;

public class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    public async Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken ct)
    {
        // On SQLite, Serializable maps to "BEGIN IMMEDIATE": the write lock is taken up front,
        // so a concurrent check-then-insert waits instead of reading stale data.
        var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        return new EfTransaction(transaction);
    }

    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);

    private sealed class EfTransaction(IDbContextTransaction transaction) : IUnitOfWorkTransaction
    {
        public Task CommitAsync(CancellationToken ct) => transaction.CommitAsync(ct);

        public ValueTask DisposeAsync() => transaction.DisposeAsync();
    }
}
