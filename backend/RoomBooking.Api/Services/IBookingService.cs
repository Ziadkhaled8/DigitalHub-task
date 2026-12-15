using RoomBooking.Api.Dtos;

namespace RoomBooking.Api.Services;

public interface IBookingService
{
    Task<BookingResponse> GetByIdAsync(int id, CancellationToken ct);

    /// <summary>Bookings of a room on one calendar day in the office time zone, ordered by start time.</summary>
    Task<IReadOnlyList<BookingResponse>> GetForRoomOnDayAsync(int roomId, DateOnly? date, CancellationToken ct);

    Task<BookingResponse> CreateAsync(CreateBookingRequest request, CancellationToken ct);
}
