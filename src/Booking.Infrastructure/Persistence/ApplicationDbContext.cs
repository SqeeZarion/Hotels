using Microsoft.EntityFrameworkCore;
using Booking.Domain.Entities;
using Booking.Infrastructure.Persistence.Configurations;
using BookingEnity = Booking.Domain.Entities.Booking;

namespace Booking.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public DbSet<Hotel> Hotels => Set<Hotel>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<BookingEnity> Bookings => Set<BookingEnity>();

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        IdentityConfiguration.Configure(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);
    }
}