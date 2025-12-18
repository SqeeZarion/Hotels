using System.Text;
using Booking.API.Auth;
using Booking.API.Middlewares;
using Booking.Application.Interfaces.Repositories;
using Booking.Application.Interfaces.Services;
using Booking.Application.UseCases;
using Booking.Application.UseCases.Hotels;
using Booking.Application.UseCases.Rooms;
using Booking.Application.UseCases.Statistics;
using Booking.Domain.Application.UseCases;
using Booking.Infrastructure.Dapper;
using Booking.Infrastructure.Identity;
using Booking.Infrastructure.Persistence;
using Booking.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;

var runningInContainer =
    Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true";

/* =========================
 * Controllers & Swagger
 * ========================= */
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

/* =========================
 * Database (EF Core)
 * ========================= */
var cs =
    Environment.GetEnvironmentVariable("CONNECTIONSTRINGS__DEFAULTCONNECTION")
    ?? configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(cs))
{
    throw new InvalidOperationException(
        "Missing ConnectionStrings:DefaultConnection (ENV або appsettings).");
}

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseMySql(
        cs,
        new MySqlServerVersion(new Version(8, 0, 36))
    );
});


/* =========================
 * Kestrel — REST API
 * ========================= */
builder.WebHost.ConfigureKestrel(options =>
{
    if (runningInContainer)
    {
        // 🌐 REST API (Docker)
        options.ListenAnyIP(8080, listen =>
        {
            listen.Protocols = HttpProtocols.Http1;
        });
    }
    else
    {
        // 🌐 REST API (local)
        options.ListenLocalhost(7000, listen =>
        {
            listen.Protocols = HttpProtocols.Http1;
            listen.UseHttps();
        });
    }
});

/* =========================
 * Identity
 * ========================= */
builder.Services
    .AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequireDigit = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 6;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

/* =========================
 * JWT Authentication
 * ========================= */
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = configuration["Jwt:Issuer"],
            ValidAudience = configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!)
            )
        };
    });

builder.Services.AddAuthorization();

/* =========================
 * JWT Token Generator
 * ========================= */
builder.Services.AddScoped<JwtTokenGenerator>();

/* =========================
 * Repositories (Infrastructure)
 * ========================= */
builder.Services.AddScoped<IHotelRepository, HotelRepository>();
builder.Services.AddScoped<IRoomRepository, RoomRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();

/* =========================
 * Dapper / Statistics
 * ========================= */
// builder.Services.AddScoped<IStatisticsService, StatisticsService>();
// builder.Services.AddScoped<GetBookingStatisticsUseCase>();

/* =========================
 * UseCases
 * ========================= */
// Bookings
builder.Services.AddScoped<CreateBookingUseCase>();
builder.Services.AddScoped<GetUserBookingsUseCase>();

// Hotels
builder.Services.AddScoped<CreateHotelUseCase>();
builder.Services.AddScoped<GetHotelsUseCase>();
builder.Services.AddScoped<GetHotelByIdUseCase>(); 

// Rooms
builder.Services.AddScoped<CreateRoomUseCase>();
builder.Services.AddScoped<GetRoomsByHotelUseCase>();

/* =========================
 * Middlewares
 * ========================= */
// builder.Services.AddScoped<GlobalExceptionMiddleware>();

var app = builder.Build();

/* =========================
 * Database & Role seeding
 * ========================= */
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    var dbContext = services.GetRequiredService<ApplicationDbContext>();

    const int maxRetries = 10;
    var delay = TimeSpan.FromSeconds(3);

    for (var attempt = 1; attempt <= maxRetries; attempt++)
    {
        try
        {
            logger.LogInformation("Attempt {Attempt} to migrate database...", attempt);

            await dbContext.Database.MigrateAsync();

            var roleManager = services.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
            await RoleSeeder.SeedAsync(roleManager);

            logger.LogInformation("Database migrated and roles seeded successfully.");
            break;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Database not ready yet (attempt {Attempt})", attempt);

            if (attempt == maxRetries)
                throw;

            await Task.Delay(delay);
        }
    }
}

/* =========================
 * HTTP pipeline
 * ========================= */
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
