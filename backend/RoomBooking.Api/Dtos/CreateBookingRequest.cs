using System.ComponentModel.DataAnnotations;

namespace RoomBooking.Api.Dtos;

public class CreateBookingRequest
{
    [Required]
    public int? RoomId { get; set; }

    [Required, StringLength(200)]
    public string Title { get; set; } = "";

    /// <summary>Name of the person booking the room.</summary>
    [Required, StringLength(100)]
    public string BookedBy { get; set; } = "";

    /// <summary>Email of the booker. Required later to cancel the booking.</summary>
    [Required, EmailAddress, StringLength(200)]
    public string BookedByEmail { get; set; } = "";

    /// <summary>ISO 8601 instant with an offset, e.g. 2026-12-20T09:00:00+02:00 or ...Z.</summary>
    [Required]
    public DateTimeOffset? StartTime { get; set; }

    [Required]
    public DateTimeOffset? EndTime { get; set; }
}
