using CommunityToolkit.Mvvm.ComponentModel;
using JamSpace.Shared.DTOs;

namespace JamSpace.Admin.ViewModels;

public partial class TimelineBookingItem : ObservableObject
{
    public BookingSummaryDto Booking { get; }
    public double LeftMargin { get; }
    public double Width { get; }
    public string BlockColor { get; }

    public TimelineBookingItem(BookingSummaryDto booking, TimeSpan dayStart, string color = "#7C4DFF")
    {
        Booking = booking;
        BlockColor = color;

        var offset = booking.StartTime - dayStart;
        LeftMargin = Math.Max(0, offset.TotalMinutes);

        var duration = booking.EndTime - booking.StartTime;
        Width = Math.Max(20, duration.TotalMinutes); // Minimum 20px so it's always visible
    }
}

public class RoomTimeline
{
    public string RoomName { get; set; } = string.Empty;
    public string RoomColor { get; set; } = "#7C4DFF";
    public List<TimelineBookingItem> Bookings { get; set; } = new();
}
