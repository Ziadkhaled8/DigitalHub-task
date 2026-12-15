using RoomBooking.Api.Entities;
using RoomBooking.Api.Repositories;

namespace RoomBooking.Tests.Fakes;

public class FakeRoomRepository(IEnumerable<Room> rooms) : IRoomRepository
{
    public List<Room> Rooms { get; } = rooms.ToList();

    /// <summary>Bookings considered by <see cref="GetAvailableAsync"/>; wired up by <see cref="FakeBookingRepository"/>.</summary>
    public IEnumerable<Booking> Bookings { get; set; } = [];

    public Task<List<Room>> GetAllAsync(CancellationToken ct) => Task.FromResult(Rooms.ToList());

    public Task<Room?> GetByIdAsync(int id, CancellationToken ct) =>
        Task.FromResult(Rooms.FirstOrDefault(r => r.Id == id));

    public Task<List<Room>> GetAvailableAsync(
        DateTimeOffset start, DateTimeOffset end, int minCapacity, CancellationToken ct) =>
        Task.FromResult(Rooms
            .Where(r => r.Capacity >= minCapacity)
            .Where(r => !Bookings.Any(b => b.RoomId == r.Id && b.StartTime < end && b.EndTime > start))
            .OrderBy(r => r.Capacity).ThenBy(r => r.Id)
            .ToList());
}
