using Booking.Application.Interfaces.Repositories;
using Booking.Domain.Entities;

namespace Booking.Application.UseCases.Hotels;

public sealed class GetHotelByIdUseCase
{
    private readonly IHotelRepository _hotelRepository;

    public GetHotelByIdUseCase(IHotelRepository hotelRepository)
    {
        _hotelRepository = hotelRepository;
    }

    public Task<Hotel?> ExecuteAsync(Guid hotelId)
    {
        return _hotelRepository.GetByIdAsync(hotelId);
    }
}