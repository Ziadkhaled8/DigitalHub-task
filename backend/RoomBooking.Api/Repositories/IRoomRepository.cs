using RoomBooking.Api.Entities;

namespace RoomBooking.Api.Repositories;

public interface IRoomRepository
{
    Task<List<Room>> GetAllAsync(CancellationToken ct);
    Task<Room?> GetByIdAsync(int id, CancellationToken ct);
}
