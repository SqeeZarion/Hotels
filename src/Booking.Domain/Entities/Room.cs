using Booking.Domain.Exceptions;

namespace Booking.Domain.Entities;

public class Room
{
    public Guid Id { get; private set; }
    public Guid HotelId { get; private set; }
    public decimal PricePerNight { get; private set; }
    
    public int Capacity { get; private set; }

    protected Room() { }

    public Room(Guid hotelId, decimal pricePerNight, int capacity)
    {
        if (hotelId == Guid.Empty)
            throw new DomainException("HotelId is required");

        if (pricePerNight <= 0)
            throw new DomainException("Price must be greater than zero");

        if (capacity <= 0)
            throw new DomainException("Capacity must be greater than zero");

        Id = Guid.NewGuid();
        HotelId = hotelId;
        PricePerNight = pricePerNight;
        Capacity = capacity;
    }
}