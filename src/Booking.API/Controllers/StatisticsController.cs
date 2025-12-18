using Booking.Application.UseCases.Statistics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Booking.API.Controllers;

[ApiController]
[Route("api/statistics")]
[Authorize(Roles = "Admin")]
public sealed class StatisticsController : ControllerBase
{
    private readonly GetBookingStatisticsUseCase _useCase;

    public StatisticsController(GetBookingStatisticsUseCase useCase)
    {
        _useCase = useCase;
    }

    [HttpGet]
    public async Task<IActionResult> Get(
        DateTime from,
        DateTime to)
    {
        return Ok(await _useCase.ExecuteAsync(from, to));
    }
}
