using Booking.Application.Interfaces.Repositories;
using Booking.Domain.Entities;

namespace Booking.Application.UseCases.Rooms;

public sealed class GetRoomsByHotelUseCase
{
    private readonly IRoomRepository _roomRepository;

    public GetRoomsByHotelUseCase(IRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;
    }

    public Task<IEnumerable<Room>> ExecuteAsync(Guid hotelId)
    {
        return _roomRepository.GetByHotelAsync(hotelId);
    }
}