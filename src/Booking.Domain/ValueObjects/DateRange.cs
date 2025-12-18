using Booking.Domain.Exceptions;

namespace Booking.Domain.ValueObjects;

public class DateRange
{
    public DateTime CheckIn { get; }
    public DateTime CheckOut { get; }

    public DateRange(DateTime checkIn, DateTime checkOut)
    {
        if (checkOut <= checkIn)
            throw new DomainException("Check-out must be after check-in");

        CheckIn = checkIn;
        CheckOut = checkOut;
    }

    public bool Overlaps(DateRange other)
    {
        return CheckIn < other.CheckOut && other.CheckIn < CheckOut;
    }
}