using Booking.Application.Interfaces.Repositories;
using Booking.Domain.Entities;

namespace Booking.Application.UseCases.Rooms;

public sealed class CreateRoomUseCase
{
    private readonly IRoomRepository _roomRepository;

    public CreateRoomUseCase(IRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;
    }

    public async Task<Guid> ExecuteAsync(
        Guid hotelId,
        string number,
        int capacity,
        decimal pricePerNight)
    {
        var room = new Room(
            hotelId: hotelId,
            capacity: capacity,
            pricePerNight: pricePerNight
        );

        await _roomRepository.AddAsync(room);

        return room.Id;
    }
}