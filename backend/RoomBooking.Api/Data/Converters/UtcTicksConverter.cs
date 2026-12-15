using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace RoomBooking.Api.Data.Converters;

/// <summary>
/// The SQLite provider cannot translate comparisons or ordering on <see cref="DateTimeOffset"/>,
/// so every instant is stored as UTC ticks in an INTEGER column.
/// </summary>
public class UtcTicksConverter() : ValueConverter<DateTimeOffset, long>(
    v => v.UtcTicks,
    v => new DateTimeOffset(v, TimeSpan.Zero));
