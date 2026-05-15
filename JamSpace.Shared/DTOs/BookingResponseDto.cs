namespace JamSpace.Shared.DTOs;

public class BookingResponseDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public int? BookingId { get; set; }
}
