using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;
using RoomBooking.Api.Dtos;
using RoomBooking.Api.Entities;
using RoomBooking.Api.Exceptions;
using RoomBooking.Api.Options;
using RoomBooking.Api.Repositories;

namespace RoomBooking.Api.Services;

public class BookingService(
    IBookingRepository bookings,
    IRoomRepository rooms,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider,
    OfficeTimeZone officeTimeZone,
    IOptions<OfficeOptions> officeOptions) : IBookingService
{
    private static readonly EmailAddressAttribute EmailValidator = new();
    private readonly OfficeOptions _office = officeOptions.Value;

    public async Task<BookingResponse> GetByIdAsync(int id, CancellationToken ct)
    {
        var booking = await bookings.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Booking {id} was not found.");
        return BookingResponse.From(booking, booking.Room.Name);
    }

    public async Task<IReadOnlyList<BookingResponse>> GetForRoomOnDayAsync(
        int roomId, DateOnly? date, CancellationToken ct)
    {
        if (date is null)
            throw new BookingRuleException("The 'date' query parameter is required (format yyyy-MM-dd).");

        var room = await rooms.GetByIdAsync(roomId, ct)
            ?? throw new NotFoundException($"Room {roomId} was not found.");

        var (fromUtc, toUtc) = BookingRules.OfficeDayWindow(date.Value, officeTimeZone.Info);
        var dayBookings = await bookings.GetByRoomInRangeAsync(roomId, fromUtc, toUtc, ct);
        return dayBookings.Select(b => BookingResponse.From(b, room.Name)).ToList();
    }

    public async Task<BookingResponse> CreateAsync(CreateBookingRequest request, CancellationToken ct)
    {
        var start = request.StartTime!.Value.ToUniversalTime();
        var end = request.EndTime!.Value.ToUniversalTime();
        var roomId = request.RoomId!.Value;

        BookingRules.ValidateSlot(start, end, timeProvider.GetUtcNow(), officeTimeZone.Info, _office);

        var room = await rooms.GetByIdAsync(roomId, ct)
            ?? throw new NotFoundException($"Room {roomId} was not found.");

        await using var transaction = await unitOfWork.BeginTransactionAsync(ct);

        if (await bookings.HasOverlapAsync(roomId, start, end, ct))
            throw new ConflictException($"{room.Name} is already booked for part of this time slot.");

        var booking = new Booking
        {
            RoomId = roomId,
            Title = request.Title.Trim(),
            BookedBy = request.BookedBy.Trim(),
            BookedByEmail = request.BookedByEmail.Trim(),
            StartTime = start,
            EndTime = end,
            CreatedAt = timeProvider.GetUtcNow(),
        };
        bookings.Add(booking);

        await unitOfWork.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        return BookingResponse.From(booking, room.Name);
    }

    public async Task CancelAsync(int id, string? email, CancellationToken ct)
    {
        var trimmedEmail = email?.Trim();
        if (string.IsNullOrEmpty(trimmedEmail) || !EmailValidator.IsValid(trimmedEmail))
            throw new BookingRuleException("A valid 'email' query parameter is required to cancel a booking.");

        var booking = await bookings.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Booking {id} was not found.");

        if (!string.Equals(booking.BookedByEmail, trimmedEmail, StringComparison.OrdinalIgnoreCase))
            throw new ForbiddenException("That email doesn't match the email used to make this booking.");

        if (booking.EndTime <= timeProvider.GetUtcNow())
            throw new BookingRuleException("This booking has already ended and can no longer be cancelled.");

        bookings.Remove(booking);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
