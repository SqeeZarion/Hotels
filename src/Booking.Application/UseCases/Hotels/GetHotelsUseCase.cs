using Booking.Application.Interfaces.Repositories;
using Booking.Domain.Entities;

namespace Booking.Application.UseCases.Hotels;

public sealed class GetHotelsUseCase
{
    private readonly IHotelRepository _hotelRepository;

    public GetHotelsUseCase(IHotelRepository hotelRepository)
    {
        _hotelRepository = hotelRepository;
    }

    public Task<IEnumerable<Hotel>> ExecuteAsync()
    {
        return _hotelRepository.GetAllAsync();
    }
}