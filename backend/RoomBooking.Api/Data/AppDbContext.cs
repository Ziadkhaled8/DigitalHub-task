using Microsoft.EntityFrameworkCore;
using RoomBooking.Api.Data.Converters;
using RoomBooking.Api.Entities;

namespace RoomBooking.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTimeOffset>().HaveConversion<UtcTicksConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Room>(room =>
        {
            room.Property(r => r.Name).HasMaxLength(100).IsRequired();
            room.HasData(SeedData.Rooms);
        });

        modelBuilder.Entity<Booking>(booking =>
        {
            booking.Property(b => b.Title).HasMaxLength(200).IsRequired();
            booking.Property(b => b.BookedBy).HasMaxLength(100).IsRequired();
            booking.Property(b => b.BookedByEmail).HasMaxLength(200).IsRequired();

            booking.HasOne(b => b.Room)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Cascade);

            booking.HasIndex(b => new { b.RoomId, b.StartTime, b.EndTime });
        });
    }
}
