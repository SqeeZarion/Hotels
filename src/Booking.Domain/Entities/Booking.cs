using Booking.Domain.Exceptions;
using Booking.Domain.ValueObjects;

namespace Booking.Domain.Entities;

public class Booking
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid RoomId { get; private set; }
    public DateRange Period { get; private set; }

    protected Booking() { }

    public Booking(Guid userId, Guid roomId, DateRange period)
    {
        if (userId == Guid.Empty)
            throw new DomainException("UserId is required");

        if (roomId == Guid.Empty)
            throw new DomainException("RoomId is required");

        UserId = userId;
        RoomId = roomId;
        Period = period;
        Id = Guid.NewGuid();
    }

    public bool ConflictsWith(Booking other)
    {
        if (RoomId != other.RoomId)
            return false;

        return Period.Overlaps(other.Period);
    }
}