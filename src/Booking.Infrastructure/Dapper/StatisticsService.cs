using Dapper;
using System.Data;
using Booking.Application.DTOs;
using Booking.Application.Interfaces.Services;

namespace Booking.Infrastructure.Dapper;

public sealed class StatisticsService : IStatisticsService
{
    private readonly IDbConnection _connection;

    public StatisticsService(IDbConnection connection)
    {
        _connection = connection;
    }

    public async Task<BookingStatisticsDto> GetStatisticsAsync(
        DateTime from,
        DateTime to)
    {
        const string sql = """
                               SELECT 
                                   DATE(b.CheckIn) AS Date,
                                   COUNT(*)        AS BookingsCount
                               FROM Bookings b
                               WHERE b.CheckIn >= @from AND b.CheckOut <= @to
                               GROUP BY DATE(b.CheckIn)
                               ORDER BY Date;
                           
                               SELECT 
                                   COUNT(*)               AS TotalBookings,
                                   COUNT(DISTINCT RoomId) AS TotalRoomsBooked
                               FROM Bookings
                               WHERE CheckIn >= @from AND CheckOut <= @to;
                           """;

        using var multi = await _connection.QueryMultipleAsync(
            sql, new { from, to });

        var dailyStats = (await multi.ReadAsync<DailyBookingStatDto>())
            .ToList();

        var totals = await multi.ReadSingleAsync();

        return new BookingStatisticsDto(
            From: from,
            To: to,
            TotalBookings: (int)totals.TotalBookings,
            TotalRoomsBooked: (int)totals.TotalRoomsBooked,
            DailyStats: dailyStats
        );
    }
}