using RoomBooking.Api.Exceptions;
using RoomBooking.Api.Options;

namespace RoomBooking.Api.Services;

/// <summary>
/// Time rules shared by booking creation and the free-rooms search.
/// Inputs are instants; calendar rules (same day, working hours) are evaluated in the office time zone.
/// </summary>
public static class BookingRules
{
    public static void ValidateSlot(
        DateTimeOffset start, DateTimeOffset end, DateTimeOffset nowUtc, TimeZoneInfo officeZone, OfficeOptions options)
    {
        if (end <= start)
            throw new BookingRuleException("End time must be after start time.");

        if (start < nowUtc)
            throw new BookingRuleException("A booking cannot start in the past.");

        var localStart = TimeZoneInfo.ConvertTime(start, officeZone);
        var localEnd = TimeZoneInfo.ConvertTime(end, officeZone);

        if (localStart.Date != localEnd.Date)
            throw new BookingRuleException("A booking must start and end on the same day.");

        var open = TimeSpan.FromHours(options.OpenHour);
        var close = TimeSpan.FromHours(options.CloseHour);
        if (localStart.TimeOfDay < open || localEnd.TimeOfDay > close)
            throw new BookingRuleException(
                $"Bookings must fall within working hours ({open:hh\\:mm} to {close:hh\\:mm}).");

        if (end - start > TimeSpan.FromHours(options.MaxDurationHours))
            throw new BookingRuleException($"A booking cannot be longer than {options.MaxDurationHours} hours.");
    }

    /// <summary>The UTC window [from, to) covering one calendar day in the office time zone.</summary>
    public static (DateTimeOffset FromUtc, DateTimeOffset ToUtc) OfficeDayWindow(DateOnly date, TimeZoneInfo officeZone)
    {
        var startLocal = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        var endLocal = date.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        return (
            new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(startLocal, officeZone)),
            new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(endLocal, officeZone)));
    }
}
