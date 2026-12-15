using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using RoomBooking.Api.Dtos;
using static RoomBooking.Tests.OfficeTime;

namespace RoomBooking.Tests.Integration;

public class BookingsApiTests : IDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly HttpClient _client;

    public BookingsApiTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose() => _factory.Dispose();

    private static object Body(int roomId, DateTimeOffset start, DateTimeOffset end, string email = "zeyad@example.com") => new
    {
        roomId,
        title = "Planning",
        bookedBy = "Zeyad",
        bookedByEmail = email,
        startTime = start,
        endTime = end,
    };

    private static async Task<JsonElement> ReadProblem(HttpResponseMessage response)
    {
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    [Fact]
    public async Task PostBooking_ValidRequest_Returns201WithLocation()
    {
        var response = await _client.PostAsJsonAsync("/api/bookings", Body(1, At(2026, 3, 3, 10), At(2026, 3, 3, 11)));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var booking = await response.Content.ReadFromJsonAsync<BookingResponse>();
        Assert.Equal($"/api/bookings/{booking!.Id}", response.Headers.Location?.AbsolutePath);
    }

    [Fact]
    public async Task PostBooking_RuleViolation_Returns400ProblemDetailsWithDetail()
    {
        var response = await _client.PostAsJsonAsync("/api/bookings", Body(1, At(2026, 3, 3, 10), At(2026, 3, 3, 15)));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await ReadProblem(response);
        Assert.Equal(400, problem.GetProperty("status").GetInt32());
        Assert.Equal("A booking cannot be longer than 4 hours.", problem.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task PostBooking_InvalidShape_Returns400WithErrorsDictionary()
    {
        var response = await _client.PostAsJsonAsync("/api/bookings", new { title = "", bookedByEmail = "nope" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await ReadProblem(response);
        var errors = problem.GetProperty("errors");
        Assert.True(errors.TryGetProperty("Title", out _));
        Assert.True(errors.TryGetProperty("BookedByEmail", out _));
    }

    [Fact]
    public async Task PostBooking_Overlap_Returns409ProblemDetails()
    {
        await _client.PostAsJsonAsync("/api/bookings", Body(1, At(2026, 3, 3, 10), At(2026, 3, 3, 11)));

        var response = await _client.PostAsJsonAsync("/api/bookings", Body(1, At(2026, 3, 3, 10, 30), At(2026, 3, 3, 11, 30)));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var problem = await ReadProblem(response);
        Assert.Contains("already booked", problem.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task PostBooking_ConcurrentIdenticalRequests_ExactlyOneSucceeds()
    {
        const int parallelRequests = 10;
        using var gate = new SemaphoreSlim(0);

        var tasks = Enumerable.Range(0, parallelRequests).Select(async _ =>
        {
            await gate.WaitAsync();
            return await _client.PostAsJsonAsync("/api/bookings", Body(2, At(2026, 3, 3, 14), At(2026, 3, 3, 15)));
        }).ToList();
        gate.Release(parallelRequests);
        var responses = await Task.WhenAll(tasks);

        Assert.Equal(1, responses.Count(r => r.StatusCode == HttpStatusCode.Created));
        Assert.Equal(parallelRequests - 1, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));

        var day = await _client.GetFromJsonAsync<List<BookingResponse>>("/api/rooms/2/bookings?date=2026-03-03");
        Assert.Single(day!);
    }

    [Fact]
    public async Task GetDayBookings_MissingDate_Returns400()
    {
        var response = await _client.GetAsync("/api/rooms/1/bookings");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await ReadProblem(response);
        Assert.Contains("date", problem.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task GetDayBookings_ResponseDoesNotExposeBookerEmail()
    {
        await _client.PostAsJsonAsync("/api/bookings", Body(1, At(2026, 3, 3, 10), At(2026, 3, 3, 11), "secret.owner@example.com"));

        var json = await _client.GetStringAsync("/api/rooms/1/bookings?date=2026-03-03");

        Assert.DoesNotContain("secret.owner@example.com", json);
        Assert.Contains("s***@example.com", json);
    }

    [Fact]
    public async Task DeleteBooking_WrongEmail_Returns403ThenCorrectEmailReturns204()
    {
        var created = await _client.PostAsJsonAsync("/api/bookings", Body(1, At(2026, 3, 3, 10), At(2026, 3, 3, 11)));
        var booking = await created.Content.ReadFromJsonAsync<BookingResponse>();

        var forbidden = await _client.DeleteAsync($"/api/bookings/{booking!.Id}?email=other@example.com");
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        await ReadProblem(forbidden);

        var deleted = await _client.DeleteAsync($"/api/bookings/{booking.Id}?email=ZEYAD@example.com");
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
    }

    [Fact]
    public async Task GetAvailable_ExcludesBookedRoom()
    {
        await _client.PostAsJsonAsync("/api/bookings", Body(1, At(2026, 3, 3, 10), At(2026, 3, 3, 11)));

        var start = Uri.EscapeDataString(At(2026, 3, 3, 10).ToString("O"));
        var end = Uri.EscapeDataString(At(2026, 3, 3, 11).ToString("O"));
        var rooms = await _client.GetFromJsonAsync<List<RoomResponse>>($"/api/rooms/available?start={start}&end={end}&minCapacity=5");

        Assert.DoesNotContain(rooms!, r => r.Id == 1);
        Assert.All(rooms!, r => Assert.True(r.Capacity >= 5));
    }
}
