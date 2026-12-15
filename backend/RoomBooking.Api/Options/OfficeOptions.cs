namespace RoomBooking.Api.Options;

public class OfficeOptions
{
    public const string SectionName = "Office";

    /// <summary>IANA or Windows time zone id. Booking rules are evaluated in this zone.</summary>
    public string TimeZoneId { get; set; } = "Africa/Cairo";

    public int OpenHour { get; set; } = 8;
    public int CloseHour { get; set; } = 20;
    public int MaxDurationHours { get; set; } = 4;
}
