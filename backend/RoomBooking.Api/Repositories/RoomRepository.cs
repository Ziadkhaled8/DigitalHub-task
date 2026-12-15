using Microsoft.EntityFrameworkCore;
using RoomBooking.Api.Data;
using RoomBooking.Api.Entities;

namespace RoomBooking.Api.Repositories;

public class RoomRepository(AppDbContext db) : IRoomRepository
{
    public Task<List<Room>> GetAllAsync(CancellationToken ct) =>
        db.Rooms.AsNoTracking().OrderBy(r => r.Id).ToListAsync(ct);

    public Task<Room?> GetByIdAsync(int id, CancellationToken ct) =>
        db.Rooms.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id, ct);
}
