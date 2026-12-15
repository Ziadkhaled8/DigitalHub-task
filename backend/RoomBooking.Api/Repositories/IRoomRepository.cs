using RoomBooking.Api.Entities;

namespace RoomBooking.Api.Repositories;

public interface IRoomRepository
{
    Task<List<Room>> GetAllAsync(CancellationToken ct);
    Task<Room?> GetByIdAsync(int id, CancellationToken ct);

    /// <summary>Rooms with at least <paramref name="minCapacity"/> seats and no booking overlapping [start, end).</summary>
    Task<List<Room>> GetAvailableAsync(DateTimeOffset start, DateTimeOffset end, int minCapacity, CancellationToken ct);
}
