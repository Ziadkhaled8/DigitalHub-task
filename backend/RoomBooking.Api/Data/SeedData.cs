using RoomBooking.Api.Entities;

namespace RoomBooking.Api.Data;

public static class SeedData
{
    public static readonly Room[] Rooms =
    [
        new() { Id = 1, Name = "Nile", Capacity = 6, Floor = 1 },
        new() { Id = 2, Name = "Pyramid", Capacity = 10, Floor = 1 },
        new() { Id = 3, Name = "Sphinx", Capacity = 4, Floor = 2 },
        new() { Id = 4, Name = "Karnak", Capacity = 20, Floor = 2 },
        new() { Id = 5, Name = "Luxor", Capacity = 8, Floor = 3 },
    ];
}
