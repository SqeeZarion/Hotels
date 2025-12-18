using Booking.Application.DTOs;
using Booking.Application.DTOs.Statistics;
using Booking.Application.Interfaces.Services;

namespace Booking.Application.UseCases.Statistics;

public sealed class GetBookingStatisticsUseCase
{
    private readonly IStatisticsService _statisticsService;

    public GetBookingStatisticsUseCase(
        IStatisticsService statisticsService)
    {
        _statisticsService = statisticsService;
    }

    public async Task<BookingStatisticsDto> ExecuteAsync(
        DateTime from,
        DateTime to)
    {
        if (from > to)
            throw new ArgumentException(
                "From date must be earlier than To date");

        return await _statisticsService
            .GetStatisticsAsync(from, to);
    }
}
