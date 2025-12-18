using Booking.Application.DTOs;

namespace Booking.Application.Interfaces.Services;

public interface IStatisticsService
{
    Task<BookingStatisticsDto> GetStatisticsAsync(
        DateTime from,
        DateTime to);
}