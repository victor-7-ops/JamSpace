using JamSpace.Shared.Models;

namespace JamSpace.Shared.DTOs;

public class BookingSummaryDto
{
    public int BookingId { get; set; }
    public string RoomName { get; set; } = string.Empty;
    public int RoomId { get; set; }
    public string BandName { get; set; } = string.Empty;
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public BookingStatusEnum Status { get; set; }
}
