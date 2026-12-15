using RoomBooking.Api.Entities;
using RoomBooking.Api.Repositories;

namespace RoomBooking.Tests.Fakes;

/// <summary>In-memory repository. Pending adds and removes are applied by <see cref="FakeUnitOfWork"/>.</summary>
public class FakeBookingRepository : IBookingRepository
{
    private readonly FakeRoomRepository _rooms;
    private int _nextId = 1;
    private readonly List<Booking> _pendingAdds = [];
    private readonly List<Booking> _pendingRemoves = [];

    public FakeBookingRepository(FakeRoomRepository rooms)
    {
        _rooms = rooms;
        _rooms.Bookings = Bookings;
    }

    public List<Booking> Bookings { get; } = [];

    public Booking Seed(int roomId, DateTimeOffset start, DateTimeOffset end, string email = "owner@example.com")
    {
        var booking = new Booking
        {
            Id = _nextId++,
            RoomId = roomId,
            Room = _rooms.Rooms.Single(r => r.Id == roomId),
            Title = "Existing",
            BookedBy = "Owner",
            BookedByEmail = email,
            StartTime = start.ToUniversalTime(),
            EndTime = end.ToUniversalTime(),
        };
        Bookings.Add(booking);
        return booking;
    }

    public Task<Booking?> GetByIdAsync(int id, CancellationToken ct) =>
        Task.FromResult(Bookings.FirstOrDefault(b => b.Id == id));

    public Task<List<Booking>> GetByRoomInRangeAsync(
        int roomId, DateTimeOffset fromUtc, DateTimeOffset toUtc, CancellationToken ct) =>
        Task.FromResult(Bookings
            .Where(b => b.RoomId == roomId && b.StartTime >= fromUtc && b.StartTime < toUtc)
            .OrderBy(b => b.StartTime)
            .ToList());

    public Task<bool> HasOverlapAsync(int roomId, DateTimeOffset start, DateTimeOffset end, CancellationToken ct) =>
        Task.FromResult(Bookings.Any(b => b.RoomId == roomId && b.StartTime < end && b.EndTime > start));

    public void Add(Booking booking) => _pendingAdds.Add(booking);

    public void Remove(Booking booking) => _pendingRemoves.Add(booking);

    internal void ApplyPendingChanges()
    {
        foreach (var booking in _pendingAdds)
        {
            booking.Id = _nextId++;
            Bookings.Add(booking);
        }
        foreach (var booking in _pendingRemoves)
            Bookings.Remove(booking);

        _pendingAdds.Clear();
        _pendingRemoves.Clear();
    }
}
