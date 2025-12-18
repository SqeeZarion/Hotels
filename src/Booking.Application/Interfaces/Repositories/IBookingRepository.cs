using BookEnity = Booking.Domain.Entities.Booking;

namespace Booking.Application.Interfaces.Repositories;

public interface IBookingRepository
{
    Task<IEnumerable<BookEnity>> GetByRoomAsync(Guid roomId);
    Task<IEnumerable<BookEnity>> GetByUserAsync(Guid userId);
    Task AddAsync(BookEnity booking);
}