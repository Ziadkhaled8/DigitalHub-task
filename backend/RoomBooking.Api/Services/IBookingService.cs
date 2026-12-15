using RoomBooking.Api.Dtos;

namespace RoomBooking.Api.Services;

public interface IBookingService
{
    Task<BookingResponse> GetByIdAsync(int id, CancellationToken ct);
    Task<BookingResponse> CreateAsync(CreateBookingRequest request, CancellationToken ct);
}
