using BookingEnity = Booking.Domain.Entities.Booking;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Booking.Infrastructure.Persistence.Configurations;

public sealed class BookingConfiguration : IEntityTypeConfiguration<BookingEnity>
{
    public void Configure(EntityTypeBuilder<BookingEnity> builder)
    {
        builder.ToTable("Bookings");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
            .ValueGeneratedNever();

        builder.Property(b => b.RoomId)
            .IsRequired();

        builder.Property(b => b.UserId)
            .IsRequired();

        builder.OwnsOne(b => b.Period, period =>
        {
            period.Property(p => p.CheckIn)
                .HasColumnName("CheckIn")
                .IsRequired();

            period.Property(p => p.CheckOut)
                .HasColumnName("CheckOut")
                .IsRequired();
        });

        builder.HasIndex(b => b.RoomId);
        builder.HasIndex(b => b.UserId);
    }
}