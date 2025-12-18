using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Booking.Application.DTOs;
using Booking.Application.UseCases;
using Booking.Domain.Application.UseCases;

namespace Booking.API.Controllers;

[ApiController]
[Route("api/bookings")]
[Authorize(Roles = "Client")]
public sealed class BookingsController : ControllerBase
{
    private readonly CreateBookingUseCase _createBooking;
    private readonly GetUserBookingsUseCase _getUserBookings;

    public BookingsController(
        CreateBookingUseCase createBooking,
        GetUserBookingsUseCase getUserBookings)
    {
        _createBooking = createBooking;
        _getUserBookings = getUserBookings;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateBookingRequest request)
    {
        var userId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var bookingId =
            await _createBooking.ExecuteAsync(userId, request);

        return Ok(new { bookingId });
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMy()
    {
        var userId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        return Ok(await _getUserBookings.ExecuteAsync(userId));
    }
}