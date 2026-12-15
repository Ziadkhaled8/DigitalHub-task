namespace RoomBooking.Api.Exceptions;

/// <summary>An expected failure whose message is safe to show to the client.</summary>
public abstract class AppException(string message, int statusCode, string title) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
    public string Title { get; } = title;
}

public class BookingRuleException(string message)
    : AppException(message, StatusCodes.Status400BadRequest, "Invalid booking request");

public class NotFoundException(string message)
    : AppException(message, StatusCodes.Status404NotFound, "Resource not found");

public class ForbiddenException(string message)
    : AppException(message, StatusCodes.Status403Forbidden, "Not allowed");

public class ConflictException(string message)
    : AppException(message, StatusCodes.Status409Conflict, "Booking conflict");
