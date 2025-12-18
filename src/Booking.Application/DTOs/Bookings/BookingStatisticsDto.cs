namespace Booking.Application.DTOs;

public record BookingStatisticsDto(
    DateTime From,
    DateTime To,
    int TotalBookings,
    int TotalRoomsBooked,
    IReadOnlyCollection<DailyBookingStatDto> DailyStats
);

public record DailyBookingStatDto(
    DateTime Date,
    int BookingsCount
);
