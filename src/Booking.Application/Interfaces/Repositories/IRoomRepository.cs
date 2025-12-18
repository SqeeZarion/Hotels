using Booking.Domain.Entities;

namespace Booking.Application.Interfaces.Repositories;

public interface IRoomRepository
{
    Task<Room> GetByIdAsync(Guid id);
    Task AddAsync(Room room);
    Task<IEnumerable<Room>> GetByHotelAsync(Guid hotelId);
}