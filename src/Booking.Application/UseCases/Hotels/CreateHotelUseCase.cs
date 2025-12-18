using Booking.Application.Interfaces.Repositories;
using Booking.Domain.Entities;

namespace Booking.Application.UseCases.Hotels;

public sealed class CreateHotelUseCase
{
    private readonly IHotelRepository _hotelRepository;

    public CreateHotelUseCase(IHotelRepository hotelRepository)
    {
        _hotelRepository = hotelRepository;
    }

    public async Task<Guid> ExecuteAsync(string name, string address, string description)
    {
        var hotel = new Hotel(
            name: name,
            address: address,
            description:description
        );

        await _hotelRepository.AddAsync(hotel);

        return hotel.Id;
    }
}