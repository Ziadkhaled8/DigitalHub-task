using RoomBooking.Api.Repositories;

namespace RoomBooking.Tests.Fakes;

public class FakeUnitOfWork(FakeBookingRepository bookings) : IUnitOfWork
{
    public int TransactionsStarted { get; private set; }
    public int TransactionsCommitted { get; private set; }

    public Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken ct)
    {
        TransactionsStarted++;
        return Task.FromResult<IUnitOfWorkTransaction>(new FakeTransaction(this));
    }

    public Task SaveChangesAsync(CancellationToken ct)
    {
        bookings.ApplyPendingChanges();
        return Task.CompletedTask;
    }

    private sealed class FakeTransaction(FakeUnitOfWork owner) : IUnitOfWorkTransaction
    {
        public Task CommitAsync(CancellationToken ct)
        {
            owner.TransactionsCommitted++;
            return Task.CompletedTask;
        }

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}
