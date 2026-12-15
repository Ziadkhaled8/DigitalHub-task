using RoomBooking.Api.Options;

namespace RoomBooking.Tests;

/// <summary>Helpers for building instants from office-local wall-clock times.</summary>
public static class OfficeTime
{
    public static readonly TimeZoneInfo Zone = OfficeTimeZone.Resolve("Africa/Cairo").Info;

    public static readonly OfficeOptions Options = new();

    public static DateTimeOffset At(int year, int month, int day, int hour, int minute = 0)
    {
        var local = new DateTime(year, month, day, hour, minute, 0, DateTimeKind.Unspecified);
        return new DateTimeOffset(local, Zone.GetUtcOffset(local));
    }
}
