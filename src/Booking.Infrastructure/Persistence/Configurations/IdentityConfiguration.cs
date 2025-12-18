using Booking.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Booking.Infrastructure.Persistence.Configurations;

public static class IdentityConfiguration
{
    public static void Configure(ModelBuilder builder)
    {
        builder.Entity<ApplicationUser>(b =>
        {
            b.ToTable("Users");
            b.Property(u => u.Id).ValueGeneratedNever();
        });

        builder.Entity<IdentityRole<Guid>>(b =>
        {
            b.ToTable("Roles");
            b.Property(r => r.Id).ValueGeneratedNever();
        });
    }
}