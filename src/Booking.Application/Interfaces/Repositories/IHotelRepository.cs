using Booking.Domain.Entities;

namespace Booking.Application.Interfaces.Repositories;

public interface IHotelRepository
{
    Task<Hotel?> GetByIdAsync(Guid id);
    Task<IEnumerable<Hotel>> GetAllAsync();
    Task AddAsync(Hotel hotel);
}