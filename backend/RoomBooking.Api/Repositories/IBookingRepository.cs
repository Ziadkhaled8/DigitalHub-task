using RoomBooking.Api.Entities;

namespace RoomBooking.Api.Repositories;

public interface IBookingRepository
{
    Task<Booking?> GetByIdAsync(int id, CancellationToken ct);

    /// <summary>Bookings of a room starting in [<paramref name="fromUtc"/>, <paramref name="toUtc"/>), ordered by start.</summary>
    Task<List<Booking>> GetByRoomInRangeAsync(int roomId, DateTimeOffset fromUtc, DateTimeOffset toUtc, CancellationToken ct);

    /// <summary>True when the room has a booking with start &lt; <paramref name="end"/> and end &gt; <paramref name="start"/>.</summary>
    Task<bool> HasOverlapAsync(int roomId, DateTimeOffset start, DateTimeOffset end, CancellationToken ct);

    void Add(Booking booking);

    void Remove(Booking booking);
}
