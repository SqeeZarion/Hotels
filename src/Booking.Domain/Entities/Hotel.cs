using Booking.Domain.Exceptions;

namespace Booking.Domain.Entities;

public class Hotel
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Address { get; private set; }
    public string Description { get; private set; }

    private readonly List<Room> _rooms = new();
    public IReadOnlyCollection<Room> Rooms => _rooms.AsReadOnly();

    protected Hotel() { } // для ORM у майбутньому

    public Hotel(string name, string address, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Hotel name cannot be empty");

        Id = Guid.NewGuid();
        Name = name;
        Address = address;
        Description = description;
    }

    public void AddRoom(Room room)
    {
        if (room == null)
            throw new DomainException("Room cannot be null");

        _rooms.Add(room);
    }
}