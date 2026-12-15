namespace RoomBooking.Api.Options;

/// <summary>The resolved office time zone, registered once at startup.</summary>
public sealed class OfficeTimeZone(TimeZoneInfo info)
{
    private const string FallbackId = "Egypt Standard Time";

    public TimeZoneInfo Info { get; } = info;

    public static OfficeTimeZone Resolve(string timeZoneId)
    {
        foreach (var id in new[] { timeZoneId, FallbackId }.Distinct())
        {
            try
            {
                return new OfficeTimeZone(TimeZoneInfo.FindSystemTimeZoneById(id));
            }
            catch (Exception ex) when (ex is TimeZoneNotFoundException or InvalidTimeZoneException)
            {
            }
        }

        throw new InvalidOperationException(
            $"Office time zone '{timeZoneId}' could not be resolved (fallback '{FallbackId}' also failed). " +
            "Set Office:TimeZoneId in appsettings.json to a time zone available on this machine.");
    }
}
