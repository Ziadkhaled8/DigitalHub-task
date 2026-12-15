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

    /// <summary>Rooms that are free for the whole slot and have at least the requested capacity.</summary>
    /// <param name="start">Slot start, ISO 8601 instant.</param>
    /// <param name="end">Slot end, ISO 8601 instant.</param>
    /// <param name="minCapacity">Minimum number of seats (default 1).</param>
    /// <param name="ct">Cancellation token.</param>
    [HttpGet("available")]
    [ProducesResponseType<IReadOnlyList<RoomResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IReadOnlyList<RoomResponse>> GetAvailable(
        [FromQuery] DateTimeOffset? start, [FromQuery] DateTimeOffset? end,
        [FromQuery] int minCapacity = 1, CancellationToken ct = default) =>
        await roomService.GetAvailableAsync(start, end, minCapacity, ct);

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
