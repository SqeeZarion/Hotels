using Booking.Application.UseCases.Hotels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Booking.API.Controllers;

[ApiController]
[Route("api/hotels")]
public sealed class HotelsController : ControllerBase
{
    private readonly CreateHotelUseCase _createHotel;
    private readonly GetHotelsUseCase _getHotels;

    public HotelsController(
        CreateHotelUseCase createHotel,
        GetHotelsUseCase getHotels)
    {
        _createHotel = createHotel;
        _getHotels = getHotels;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _getHotels.ExecuteAsync());

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(
        string name,
        string address,
        string description)
    {
        var id = await _createHotel.ExecuteAsync(name, address, description);
        return CreatedAtAction(nameof(GetAll), new { id }, null);
    }
}