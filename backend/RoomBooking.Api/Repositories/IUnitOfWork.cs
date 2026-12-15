namespace RoomBooking.Api.Repositories;

public interface IUnitOfWork
{
    /// <summary>Starts a transaction that holds the database write lock until it is committed or disposed.</summary>
    Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken ct);

    Task SaveChangesAsync(CancellationToken ct);
}

public interface IUnitOfWorkTransaction : IAsyncDisposable
{
    Task CommitAsync(CancellationToken ct);
}
