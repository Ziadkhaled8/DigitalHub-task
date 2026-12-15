using RoomBooking.Api.Entities;

namespace RoomBooking.Api.Repositories;

public interface IBookingRepository
{
    Task<Booking?> GetByIdAsync(int id, CancellationToken ct);

    /// <summary>True when the room has a booking with start &lt; <paramref name="end"/> and end &gt; <paramref name="start"/>.</summary>
    Task<bool> HasOverlapAsync(int roomId, DateTimeOffset start, DateTimeOffset end, CancellationToken ct);

    void Add(Booking booking);
}
