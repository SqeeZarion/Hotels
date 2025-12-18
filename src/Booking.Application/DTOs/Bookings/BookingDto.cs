namespace Booking.Domain.Application.DTOs;

public record BookingDto(
    Guid Id,
    Guid RoomId,
    DateTime CheckIn,
    DateTime CheckOut
);
