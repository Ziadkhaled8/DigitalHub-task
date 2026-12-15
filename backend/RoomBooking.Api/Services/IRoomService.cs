using RoomBooking.Api.Dtos;

namespace RoomBooking.Api.Services;

public interface IRoomService
{
    Task<IReadOnlyList<RoomResponse>> GetAllAsync(CancellationToken ct);

    /// <summary>Rooms free for the whole slot. The slot must satisfy the same time rules as a booking.</summary>
    Task<IReadOnlyList<RoomResponse>> GetAvailableAsync(
        DateTimeOffset? start, DateTimeOffset? end, int minCapacity, CancellationToken ct);
}
