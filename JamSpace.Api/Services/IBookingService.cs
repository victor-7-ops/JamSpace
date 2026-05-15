using JamSpace.Shared.DTOs;

namespace JamSpace.Api.Services;

public interface IBookingService
{
    Task<BookingResponseDto> CreateBookingAsync(BookingRequestDto request);
    Task<IEnumerable<BookingSummaryDto>> GetBookingsByDateAsync(DateTime date);
}
