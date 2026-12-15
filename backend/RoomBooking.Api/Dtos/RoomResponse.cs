using RoomBooking.Api.Entities;

namespace RoomBooking.Api.Dtos;

public record RoomResponse(int Id, string Name, int Capacity, int Floor)
{
    public static RoomResponse From(Room room) => new(room.Id, room.Name, room.Capacity, room.Floor);
}
