using Booking.Application.DTOs;
using Booking.Application.Interfaces.Repositories;
using Booking.Domain.ValueObjects;

namespace Booking.Application.UseCases;

public class CreateBookingUseCase
{
    private readonly IRoomRepository _roomRepository;
    private readonly IBookingRepository _bookingRepository;

    public CreateBookingUseCase(
        IRoomRepository roomRepository,
        IBookingRepository bookingRepository)
    {
        _roomRepository = roomRepository;
        _bookingRepository = bookingRepository;
    }

    public async Task<Guid> ExecuteAsync(
        Guid userId,
        CreateBookingRequest request)
    {
        var room = await _roomRepository.GetByIdAsync(request.RoomId);
        if (room is null)
            throw new ApplicationException("Room not found");

        var period = new DateRange(request.CheckIn, request.CheckOut);

        var existingBookings =
            await _bookingRepository.GetByRoomAsync(room.Id);

        if (existingBookings.Any(b =>
                b.ConflictsWith(new Domain.Entities.Booking(userId, room.Id, period))))
        {
            throw new ApplicationException("Room is already booked for this period");
        }

        var booking = new Domain.Entities.Booking(userId, room.Id, period);
        await _bookingRepository.AddAsync(booking);

        return booking.Id;
    }
}
