using Microsoft.Extensions.Time.Testing;
using RoomBooking.Api.Dtos;
using RoomBooking.Api.Entities;
using RoomBooking.Api.Exceptions;
using RoomBooking.Api.Options;
using RoomBooking.Api.Services;
using RoomBooking.Tests.Fakes;
using static RoomBooking.Tests.OfficeTime;

namespace RoomBooking.Tests;

public class BookingServiceTests
{
    private const int Nile = 1;
    private const int Pyramid = 2;
    private const string OwnerEmail = "owner@example.com";

    private readonly FakeTimeProvider _clock = new(At(2026, 3, 2, 9, 0));
    private readonly FakeRoomRepository _rooms = new([
        new Room { Id = Nile, Name = "Nile", Capacity = 6, Floor = 1 },
        new Room { Id = Pyramid, Name = "Pyramid", Capacity = 10, Floor = 1 },
    ]);
    private readonly FakeBookingRepository _bookings;
    private readonly FakeUnitOfWork _unitOfWork;
    private readonly BookingService _service;

    public BookingServiceTests()
    {
        _bookings = new FakeBookingRepository(_rooms);
        _unitOfWork = new FakeUnitOfWork(_bookings);
        _service = new BookingService(
            _bookings, _rooms, _unitOfWork, _clock,
            new OfficeTimeZone(Zone), Microsoft.Extensions.Options.Options.Create(Options));
    }

    private static CreateBookingRequest Request(int roomId, DateTimeOffset start, DateTimeOffset end) => new()
    {
        RoomId = roomId,
        Title = "  Planning  ",
        BookedBy = "  Zeyad  ",
        BookedByEmail = "  zeyad@example.com ",
        StartTime = start,
        EndTime = end,
    };

    private Task<BookingResponse> Create(int roomId, DateTimeOffset start, DateTimeOffset end) =>
        _service.CreateAsync(Request(roomId, start, end), CancellationToken.None);

    // ---- Create: overlap ----

    public static TheoryData<int, int, int, int> OverlappingSlots => new()
    {
        // existing booking is 10:00-12:00; values are new start/end (hour, minute)
        { 10, 0, 12, 0 },  // identical
        { 11, 0, 13, 0 },  // starts inside existing
        { 9, 0, 11, 0 },   // ends inside existing
        { 9, 0, 13, 0 },   // fully contains existing
        { 10, 30, 11, 30 }, // fully inside existing
    };

    [Theory]
    [MemberData(nameof(OverlappingSlots))]
    public async Task CreateAsync_OverlapsExistingBooking_ThrowsConflict(int startH, int startM, int endH, int endM)
    {
        _bookings.Seed(Nile, At(2026, 3, 3, 10), At(2026, 3, 3, 12));

        await Assert.ThrowsAsync<ConflictException>(() =>
            Create(Nile, At(2026, 3, 3, startH, startM), At(2026, 3, 3, endH, endM)));
        Assert.Single(_bookings.Bookings);
    }

    [Fact]
    public async Task CreateAsync_StartsWhenExistingEnds_IsAllowed()
    {
        _bookings.Seed(Nile, At(2026, 3, 3, 10), At(2026, 3, 3, 12));

        await Create(Nile, At(2026, 3, 3, 12), At(2026, 3, 3, 13));

        Assert.Equal(2, _bookings.Bookings.Count);
    }

    [Fact]
    public async Task CreateAsync_EndsWhenExistingStarts_IsAllowed()
    {
        _bookings.Seed(Nile, At(2026, 3, 3, 10), At(2026, 3, 3, 12));

        await Create(Nile, At(2026, 3, 3, 9), At(2026, 3, 3, 10));

        Assert.Equal(2, _bookings.Bookings.Count);
    }

    [Fact]
    public async Task CreateAsync_SameSlotInDifferentRoom_IsAllowed()
    {
        _bookings.Seed(Nile, At(2026, 3, 3, 10), At(2026, 3, 3, 12));

        await Create(Pyramid, At(2026, 3, 3, 10), At(2026, 3, 3, 12));

        Assert.Equal(2, _bookings.Bookings.Count);
    }

    // ---- Create: other paths ----

    [Fact]
    public async Task CreateAsync_ValidRequest_SavesTrimmedUtcBookingInsideTransaction()
    {
        var response = await Create(Nile, At(2026, 3, 3, 10), At(2026, 3, 3, 11));

        var saved = Assert.Single(_bookings.Bookings);
        Assert.Equal("Planning", saved.Title);
        Assert.Equal("Zeyad", saved.BookedBy);
        Assert.Equal("zeyad@example.com", saved.BookedByEmail);
        Assert.Equal(TimeSpan.Zero, saved.StartTime.Offset);
        Assert.Equal(At(2026, 3, 3, 10), saved.StartTime);
        Assert.Equal(_clock.GetUtcNow(), saved.CreatedAt);
        Assert.Equal(1, _unitOfWork.TransactionsCommitted);

        Assert.Equal(saved.Id, response.Id);
        Assert.Equal("Nile", response.RoomName);
        Assert.Equal("z***@example.com", response.BookedByEmailMasked);
    }

    [Fact]
    public async Task CreateAsync_UnknownRoom_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => Create(99, At(2026, 3, 3, 10), At(2026, 3, 3, 11)));
    }

    [Fact]
    public async Task CreateAsync_RuleViolation_ThrowsBeforeTouchingTheDatabase()
    {
        await Assert.ThrowsAsync<BookingRuleException>(() => Create(99, At(2026, 3, 3, 7), At(2026, 3, 3, 9)));
        Assert.Equal(0, _unitOfWork.TransactionsStarted);
    }

    // ---- Day schedule ----

    [Fact]
    public async Task GetForRoomOnDayAsync_ReturnsOnlyThatOfficeDayOrderedByStart()
    {
        _bookings.Seed(Nile, At(2026, 3, 3, 15), At(2026, 3, 3, 16));
        _bookings.Seed(Nile, At(2026, 3, 3, 8), At(2026, 3, 3, 9));
        _bookings.Seed(Nile, At(2026, 3, 4, 8), At(2026, 3, 4, 9));
        _bookings.Seed(Pyramid, At(2026, 3, 3, 10), At(2026, 3, 3, 11));

        var result = await _service.GetForRoomOnDayAsync(Nile, new DateOnly(2026, 3, 3), CancellationToken.None);

        Assert.Equal([At(2026, 3, 3, 8), At(2026, 3, 3, 15)], result.Select(b => b.StartTime));
    }

    [Fact]
    public async Task GetForRoomOnDayAsync_MissingDate_ThrowsBookingRule()
    {
        await Assert.ThrowsAsync<BookingRuleException>(() =>
            _service.GetForRoomOnDayAsync(Nile, null, CancellationToken.None));
    }

    [Fact]
    public async Task GetForRoomOnDayAsync_UnknownRoom_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.GetForRoomOnDayAsync(99, new DateOnly(2026, 3, 3), CancellationToken.None));
    }

    // ---- Cancel ----

    [Fact]
    public async Task CancelAsync_FutureBookingWithCorrectEmail_RemovesBooking()
    {
        var booking = _bookings.Seed(Nile, At(2026, 3, 3, 10), At(2026, 3, 3, 11), OwnerEmail);

        await _service.CancelAsync(booking.Id, OwnerEmail, CancellationToken.None);

        Assert.Empty(_bookings.Bookings);
    }

    [Fact]
    public async Task CancelAsync_InProgressBooking_RemovesBooking()
    {
        var booking = _bookings.Seed(Nile, At(2026, 3, 2, 8, 30), At(2026, 3, 2, 10), OwnerEmail);

        await _service.CancelAsync(booking.Id, OwnerEmail, CancellationToken.None);

        Assert.Empty(_bookings.Bookings);
    }

    [Fact]
    public async Task CancelAsync_EndedBooking_ThrowsBookingRule()
    {
        var booking = _bookings.Seed(Nile, At(2026, 3, 2, 8), At(2026, 3, 2, 9), OwnerEmail);

        var ex = await Assert.ThrowsAsync<BookingRuleException>(() =>
            _service.CancelAsync(booking.Id, OwnerEmail, CancellationToken.None));

        Assert.Contains("already ended", ex.Message);
        Assert.Single(_bookings.Bookings);
    }

    [Fact]
    public async Task CancelAsync_WrongEmail_ThrowsForbidden()
    {
        var booking = _bookings.Seed(Nile, At(2026, 3, 3, 10), At(2026, 3, 3, 11), OwnerEmail);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            _service.CancelAsync(booking.Id, "someone@example.com", CancellationToken.None));
        Assert.Single(_bookings.Bookings);
    }

    [Fact]
    public async Task CancelAsync_EmailInDifferentCaseWithSpaces_RemovesBooking()
    {
        var booking = _bookings.Seed(Nile, At(2026, 3, 3, 10), At(2026, 3, 3, 11), OwnerEmail);

        await _service.CancelAsync(booking.Id, "  Owner@EXAMPLE.com ", CancellationToken.None);

        Assert.Empty(_bookings.Bookings);
    }

    [Fact]
    public async Task CancelAsync_UnknownId_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.CancelAsync(42, OwnerEmail, CancellationToken.None));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not-an-email")]
    public async Task CancelAsync_MissingOrMalformedEmail_ThrowsBookingRule(string? email)
    {
        var booking = _bookings.Seed(Nile, At(2026, 3, 3, 10), At(2026, 3, 3, 11), OwnerEmail);

        await Assert.ThrowsAsync<BookingRuleException>(() =>
            _service.CancelAsync(booking.Id, email, CancellationToken.None));
    }
}
