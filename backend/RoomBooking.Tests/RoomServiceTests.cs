using Microsoft.Extensions.Time.Testing;
using RoomBooking.Api.Entities;
using RoomBooking.Api.Exceptions;
using RoomBooking.Api.Options;
using RoomBooking.Api.Services;
using RoomBooking.Tests.Fakes;
using static RoomBooking.Tests.OfficeTime;

namespace RoomBooking.Tests;

public class RoomServiceTests
{
    private readonly FakeRoomRepository _rooms = new([
        new Room { Id = 1, Name = "Nile", Capacity = 6, Floor = 1 },
        new Room { Id = 2, Name = "Pyramid", Capacity = 10, Floor = 1 },
        new Room { Id = 3, Name = "Sphinx", Capacity = 4, Floor = 2 },
    ]);
    private readonly FakeBookingRepository _bookings;
    private readonly RoomService _service;

    public RoomServiceTests()
    {
        _bookings = new FakeBookingRepository(_rooms);
        _service = new RoomService(
            _rooms, new FakeTimeProvider(At(2026, 3, 2, 9, 0)),
            new OfficeTimeZone(Zone), Microsoft.Extensions.Options.Options.Create(Options));
    }

    private Task<IReadOnlyList<Api.Dtos.RoomResponse>> Available(
        DateTimeOffset? start, DateTimeOffset? end, int minCapacity = 1) =>
        _service.GetAvailableAsync(start, end, minCapacity, CancellationToken.None);

    [Fact]
    public async Task GetAvailableAsync_RoomWithOverlappingBooking_IsExcluded()
    {
        _bookings.Seed(1, At(2026, 3, 3, 10), At(2026, 3, 3, 11));

        var result = await Available(At(2026, 3, 3, 10, 30), At(2026, 3, 3, 11, 30));

        Assert.Equal([3, 2], result.Select(r => r.Id));
    }

    [Fact]
    public async Task GetAvailableAsync_BackToBackBooking_DoesNotExcludeRoom()
    {
        _bookings.Seed(1, At(2026, 3, 3, 10), At(2026, 3, 3, 11));

        var result = await Available(At(2026, 3, 3, 11), At(2026, 3, 3, 12));

        Assert.Contains(result, r => r.Id == 1);
    }

    [Fact]
    public async Task GetAvailableAsync_MinCapacity_FiltersSmallerRooms()
    {
        var result = await Available(At(2026, 3, 3, 10), At(2026, 3, 3, 11), minCapacity: 6);

        Assert.Equal([1, 2], result.Select(r => r.Id));
    }

    [Fact]
    public async Task GetAvailableAsync_InvalidSlot_ThrowsBookingRule()
    {
        await Assert.ThrowsAsync<BookingRuleException>(() => Available(At(2026, 3, 3, 19), At(2026, 3, 3, 21)));
    }

    [Fact]
    public async Task GetAvailableAsync_MissingStart_ThrowsBookingRule()
    {
        await Assert.ThrowsAsync<BookingRuleException>(() => Available(null, At(2026, 3, 3, 11)));
    }

    [Fact]
    public async Task GetAvailableAsync_MinCapacityBelowOne_ThrowsBookingRule()
    {
        await Assert.ThrowsAsync<BookingRuleException>(() =>
            Available(At(2026, 3, 3, 10), At(2026, 3, 3, 11), minCapacity: 0));
    }
}
