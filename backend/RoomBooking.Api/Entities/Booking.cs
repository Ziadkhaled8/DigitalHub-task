namespace RoomBooking.Api.Entities;

public class Booking
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public Room Room { get; set; } = null!;
    public string Title { get; set; } = "";
    public string BookedBy { get; set; } = "";
    public string BookedByEmail { get; set; } = "";

    /// <summary>Stored in UTC.</summary>
    public DateTimeOffset StartTime { get; set; }

    /// <summary>Stored in UTC.</summary>
    public DateTimeOffset EndTime { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}
