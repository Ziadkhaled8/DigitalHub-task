using RoomBooking.Api.Entities;
using RoomBooking.Api.Repositories;

namespace RoomBooking.Tests.Fakes;

public class FakeRoomRepository(IEnumerable<Room> rooms) : IRoomRepository
{
    public List<Room> Rooms { get; } = rooms.ToList();

    public Task<List<Room>> GetAllAsync(CancellationToken ct) => Task.FromResult(Rooms.ToList());

    public Task<Room?> GetByIdAsync(int id, CancellationToken ct) =>
        Task.FromResult(Rooms.FirstOrDefault(r => r.Id == id));
}
