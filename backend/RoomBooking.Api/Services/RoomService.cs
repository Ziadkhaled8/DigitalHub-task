using RoomBooking.Api.Dtos;
using RoomBooking.Api.Repositories;

namespace RoomBooking.Api.Services;

public class RoomService(IRoomRepository rooms) : IRoomService
{
    public async Task<IReadOnlyList<RoomResponse>> GetAllAsync(CancellationToken ct)
    {
        var all = await rooms.GetAllAsync(ct);
        return all.Select(RoomResponse.From).ToList();
    }
}
