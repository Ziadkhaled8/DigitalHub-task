using RoomBooking.Api.Exceptions;
using RoomBooking.Api.Services;
using static RoomBooking.Tests.OfficeTime;

namespace RoomBooking.Tests;

public class BookingRulesTests
{
    private static readonly DateTimeOffset Now = At(2026, 3, 2, 9, 0);

    private static void Validate(DateTimeOffset start, DateTimeOffset end, DateTimeOffset? now = null) =>
        BookingRules.ValidateSlot(start, end, (now ?? Now).ToUniversalTime(), Zone, Options);

    private static string ValidateExpectingError(DateTimeOffset start, DateTimeOffset end, DateTimeOffset? now = null) =>
        Assert.Throws<BookingRuleException>(() => Validate(start, end, now)).Message;

    [Fact]
    public void ValidateSlot_StartEqualsEnd_Throws()
    {
        var message = ValidateExpectingError(At(2026, 3, 3, 10), At(2026, 3, 3, 10));
        Assert.Equal("End time must be after start time.", message);
    }

    [Fact]
    public void ValidateSlot_EndBeforeStart_Throws()
    {
        var message = ValidateExpectingError(At(2026, 3, 3, 11), At(2026, 3, 3, 10));
        Assert.Equal("End time must be after start time.", message);
    }

    [Fact]
    public void ValidateSlot_StartOneMinuteInPast_Throws()
    {
        var message = ValidateExpectingError(Now.AddMinutes(-1), Now.AddMinutes(59));
        Assert.Equal("A booking cannot start in the past.", message);
    }

    [Fact]
    public void ValidateSlot_StartExactlyNow_IsAllowed()
    {
        Validate(Now, Now.AddHours(1));
    }

    [Fact]
    public void ValidateSlot_StartAt0759_Throws()
    {
        var message = ValidateExpectingError(At(2026, 3, 3, 7, 59), At(2026, 3, 3, 9));
        Assert.Contains("working hours", message);
    }

    [Fact]
    public void ValidateSlot_EndAt2001_Throws()
    {
        var message = ValidateExpectingError(At(2026, 3, 3, 19), At(2026, 3, 3, 20, 1));
        Assert.Contains("working hours", message);
    }

    [Theory]
    [InlineData(8, 12)]
    [InlineData(16, 20)]
    public void ValidateSlot_WorkingHourBoundaries_AreAllowed(int startHour, int endHour)
    {
        Validate(At(2026, 3, 3, startHour), At(2026, 3, 3, endHour));
    }

    [Fact]
    public void ValidateSlot_SpansMidnight_Throws()
    {
        var message = ValidateExpectingError(At(2026, 3, 3, 19), At(2026, 3, 4, 0));
        Assert.Equal("A booking must start and end on the same day.", message);
    }

    [Fact]
    public void ValidateSlot_InputWithForeignOffset_IsEvaluatedInOfficeTime()
    {
        // 06:00Z is 08:00 in Cairo (UTC+2 in March), so this is the first allowed minute.
        Validate(new DateTimeOffset(2026, 3, 3, 6, 0, 0, TimeSpan.Zero), new DateTimeOffset(2026, 3, 3, 7, 0, 0, TimeSpan.Zero));

        // 05:59Z is 07:59 in Cairo.
        Assert.Throws<BookingRuleException>(() => Validate(
            new DateTimeOffset(2026, 3, 3, 5, 59, 0, TimeSpan.Zero), new DateTimeOffset(2026, 3, 3, 7, 0, 0, TimeSpan.Zero)));
    }

    [Fact]
    public void ValidateSlot_OnDstStartDay_UsesSummerOffset()
    {
        // Egypt switches to UTC+3 on 2026-04-24. 05:00Z is 08:00 local that day, not 07:00.
        var now = new DateTimeOffset(2026, 4, 20, 0, 0, 0, TimeSpan.Zero);
        var start = new DateTimeOffset(2026, 4, 24, 5, 0, 0, TimeSpan.Zero);

        Validate(start, start.AddHours(4), now);

        // 17:01Z is 20:01 local, after closing time.
        Assert.Throws<BookingRuleException>(() => Validate(
            new DateTimeOffset(2026, 4, 24, 16, 0, 0, TimeSpan.Zero), new DateTimeOffset(2026, 4, 24, 17, 1, 0, TimeSpan.Zero), now));
    }

    [Fact]
    public void ValidateSlot_ExactlyFourHours_IsAllowed()
    {
        Validate(At(2026, 3, 3, 10), At(2026, 3, 3, 14));
    }

    [Fact]
    public void ValidateSlot_FourHoursOneMinute_Throws()
    {
        var message = ValidateExpectingError(At(2026, 3, 3, 10), At(2026, 3, 3, 14, 1));
        Assert.Equal("A booking cannot be longer than 4 hours.", message);
    }

    [Fact]
    public void OfficeDayWindow_ReturnsLocalMidnightToMidnightInUtc()
    {
        var (fromUtc, toUtc) = BookingRules.OfficeDayWindow(new DateOnly(2026, 3, 3), Zone);

        Assert.Equal(new DateTimeOffset(2026, 3, 2, 22, 0, 0, TimeSpan.Zero), fromUtc);
        Assert.Equal(new DateTimeOffset(2026, 3, 3, 22, 0, 0, TimeSpan.Zero), toUtc);
    }
}
