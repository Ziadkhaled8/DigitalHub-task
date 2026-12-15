namespace RoomBooking.Api.Entities;

public class Room
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Capacity { get; set; }
    public int Floor { get; set; }

    public List<Booking> Bookings { get; set; } = [];
}
