using Microsoft.AspNetCore.Mvc;
using JamSpace.Api.Services;
using JamSpace.Shared.DTOs;

namespace JamSpace.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpPost]
    public async Task<ActionResult<BookingResponseDto>> CreateBooking([FromBody] BookingRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var response = await _bookingService.CreateBookingAsync(request);

        if (!response.IsSuccess)
        {
            // Return 400 Bad Request with the detailed error message as discussed
            return BadRequest(response);
        }

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookingSummaryDto>>> GetDailyBookings([FromQuery] DateTime date)
    {
        var bookings = await _bookingService.GetBookingsByDateAsync(date);
        return Ok(bookings);
    }
}
