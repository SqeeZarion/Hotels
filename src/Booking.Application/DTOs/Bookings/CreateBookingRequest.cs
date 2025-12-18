namespace Booking.Application.DTOs;

public record CreateBookingRequest(
    Guid RoomId,
    DateTime CheckIn,
    DateTime CheckOut
);