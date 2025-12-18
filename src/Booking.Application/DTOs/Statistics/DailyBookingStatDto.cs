namespace Booking.Application.DTOs.Statistics;

public sealed record DailyBookingStatDto(
    DateTime Date,
    int Count
);