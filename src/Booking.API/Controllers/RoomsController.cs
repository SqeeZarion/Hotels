using Booking.Application.UseCases.Rooms;
using Microsoft.AspNetCore.Mvc;

namespace Booking.API.Controllers;

[ApiController]
[Route("api/rooms")]
public sealed class RoomsController : ControllerBase
{
    private readonly GetRoomsByHotelUseCase _getRooms;

    public RoomsController(GetRoomsByHotelUseCase getRooms)
    {
        _getRooms = getRooms;
    }

    [HttpGet("by-hotel/{hotelId:guid}")]
    public async Task<IActionResult> GetByHotel(Guid hotelId)
        => Ok(await _getRooms.ExecuteAsync(hotelId));
}