using Booking.Application.Interfaces.Repositories;
using Booking.Domain.Application.DTOs;

namespace Booking.Domain.Application.UseCases;

public class GetUserBookingsUseCase
{
    private readonly IBookingRepository _bookingRepository;

    public GetUserBookingsUseCase(IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }

    public async Task<IEnumerable<BookingDto>> ExecuteAsync(Guid userId)
    {
        var booking = await _bookingRepository.GetByUserAsync(userId);
        
        return booking.Select(b =>
            new BookingDto(
                b.Id,
                b.RoomId,
                b.Period.CheckIn,
                b.Period.CheckOut));
    }
}