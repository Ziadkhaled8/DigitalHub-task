using Microsoft.Extensions.Options;
using RoomBooking.Api.Dtos;
using RoomBooking.Api.Exceptions;
using RoomBooking.Api.Options;
using RoomBooking.Api.Repositories;

namespace RoomBooking.Api.Services;

public class RoomService(
    IRoomRepository rooms,
    TimeProvider timeProvider,
    OfficeTimeZone officeTimeZone,
    IOptions<OfficeOptions> officeOptions) : IRoomService
{
    public async Task<IReadOnlyList<RoomResponse>> GetAllAsync(CancellationToken ct)
    {
        var all = await rooms.GetAllAsync(ct);
        return all.Select(RoomResponse.From).ToList();
    }

    public async Task<IReadOnlyList<RoomResponse>> GetAvailableAsync(
        DateTimeOffset? start, DateTimeOffset? end, int minCapacity, CancellationToken ct)
    {
        if (start is null || end is null)
            throw new BookingRuleException("Both 'start' and 'end' query parameters are required.");
        if (minCapacity < 1)
            throw new BookingRuleException("'minCapacity' must be at least 1.");

        var startUtc = start.Value.ToUniversalTime();
        var endUtc = end.Value.ToUniversalTime();
        BookingRules.ValidateSlot(startUtc, endUtc, timeProvider.GetUtcNow(), officeTimeZone.Info, officeOptions.Value);

        var free = await rooms.GetAvailableAsync(startUtc, endUtc, minCapacity, ct);
        return free.Select(RoomResponse.From).ToList();
    }
}
