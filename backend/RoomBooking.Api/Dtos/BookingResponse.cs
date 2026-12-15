using RoomBooking.Api.Entities;

namespace RoomBooking.Api.Dtos;

/// <summary>
/// The booker's email is the cancel credential, so only a masked form is returned.
/// Times are UTC.
/// </summary>
public record BookingResponse(
    int Id,
    int RoomId,
    string RoomName,
    string Title,
    string BookedBy,
    string BookedByEmailMasked,
    DateTimeOffset StartTime,
    DateTimeOffset EndTime,
    DateTimeOffset CreatedAt)
{
    public static BookingResponse From(Booking booking, string roomName) => new(
        booking.Id,
        booking.RoomId,
        roomName,
        booking.Title,
        booking.BookedBy,
        MaskEmail(booking.BookedByEmail),
        booking.StartTime,
        booking.EndTime,
        booking.CreatedAt);

    public static string MaskEmail(string email)
    {
        var at = email.IndexOf('@');
        if (at <= 0)
            return "***";
        return $"{email[0]}***{email[at..]}";
    }
}
