using Microsoft.AspNetCore.Mvc;
using RoomBooking.Api.Dtos;
using RoomBooking.Api.Services;

namespace RoomBooking.Api.Controllers;

[ApiController]
[Route("api/rooms")]
[Produces("application/json")]
public class RoomsController(IRoomService roomService, IBookingService bookingService) : ControllerBase
{
    /// <summary>Lists all meeting rooms.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<RoomResponse>>(StatusCodes.Status200OK)]
    public async Task<IReadOnlyList<RoomResponse>> GetAll(CancellationToken ct) =>
        await roomService.GetAllAsync(ct);

    /// <summary>Bookings for a room on a given day (office time zone), ordered by start time.</summary>
    /// <param name="id">Room id.</param>
    /// <param name="date">Day in yyyy-MM-dd format. Required.</param>
    /// <param name="ct">Cancellation token.</param>
    [HttpGet("{id:int}/bookings")]
    [ProducesResponseType<IReadOnlyList<BookingResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IReadOnlyList<BookingResponse>> GetBookings(
        int id, [FromQuery] DateOnly? date, CancellationToken ct) =>
        await bookingService.GetForRoomOnDayAsync(id, date, ct);
}
