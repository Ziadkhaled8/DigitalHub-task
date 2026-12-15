using Microsoft.EntityFrameworkCore;
using RoomBooking.Api.Data;
using RoomBooking.Api.Entities;

namespace RoomBooking.Api.Repositories;

public class BookingRepository(AppDbContext db) : IBookingRepository
{
    public Task<Booking?> GetByIdAsync(int id, CancellationToken ct) =>
        db.Bookings.Include(b => b.Room).FirstOrDefaultAsync(b => b.Id == id, ct);

    public Task<bool> HasOverlapAsync(int roomId, DateTimeOffset start, DateTimeOffset end, CancellationToken ct) =>
        db.Bookings.AnyAsync(b => b.RoomId == roomId && b.StartTime < end && b.EndTime > start, ct);

    public void Add(Booking booking) => db.Bookings.Add(booking);
}
