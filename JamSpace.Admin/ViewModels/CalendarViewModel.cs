using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JamSpace.Admin.Services;
using System.Windows.Threading;

namespace JamSpace.Admin.ViewModels;

public partial class CalendarViewModel : ObservableObject
{
    private readonly JamSpaceApiClient _apiClient;
    private readonly DispatcherTimer _clockTimer;

    // Room colors for color-coded blocks
    private static readonly string[] RoomColors =
    {
        "#7C4DFF", // Deep Purple
        "#0288D1", // Blue
        "#00897B", // Teal
        "#E53935", // Red
        "#F57C00", // Orange
        "#5E35B1", // Indigo
        "#43A047", // Green
        "#D81B60", // Pink
    };

    [ObservableProperty] private DateTime _selectedDate = DateTime.Today;
    [ObservableProperty] private ObservableCollection<RoomTimeline> _roomTimelines = new();
    [ObservableProperty] private List<string> _hourLabels = new();

    // Current-time needle position (pixels from left, 1 min = 1 px)
    [ObservableProperty] private double _currentTimePosition;
    [ObservableProperty] private string _currentTimeLabel = "";
    [ObservableProperty] private bool _isToday;

    public CalendarViewModel(JamSpaceApiClient apiClient)
    {
        _apiClient = apiClient;

        // Build 12-hour labels for every hour
        for (int i = 0; i < 25; i++)
        {
            var dt = DateTime.Today.AddHours(i);
            HourLabels.Add(dt.ToString("h tt"));
        }

        UpdateTimNeedle();

        // Tick every minute to move the needle
        _clockTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(30) };
        _clockTimer.Tick += (_, _) => UpdateTimNeedle();
        _clockTimer.Start();

        _ = LoadScheduleAsync();
    }

    private void UpdateTimNeedle()
    {
        var now = DateTime.Now;
        // Position = total minutes since midnight (1 min = 1 px on the 1440px wide canvas)
        CurrentTimePosition = now.Hour * 60 + now.Minute;
        CurrentTimeLabel = now.ToString("h:mm tt");
        IsToday = SelectedDate.Date == DateTime.Today;
    }

    [RelayCommand]
    private void GoToToday()
    {
        SelectedDate = DateTime.Today;
    }

    partial void OnSelectedDateChanged(DateTime value)
    {
        IsToday = value.Date == DateTime.Today;
        _ = LoadScheduleAsync();
    }

    private async Task LoadScheduleAsync()
    {
        var rooms = await _apiClient.GetRoomsAsync();
        var bookings = await _apiClient.GetDailyBookingsAsync(SelectedDate);

        if (rooms == null) return;

        var timelines = new List<RoomTimeline>();
        int colorIndex = 0;

        foreach (var room in rooms)
        {
            var roomBookings = bookings?.Where(b => b.RoomId == room.RoomId).ToList() ?? new();
            var color = RoomColors[colorIndex % RoomColors.Length];
            colorIndex++;

            var timelineItems = roomBookings
                .Select(b => new TimelineBookingItem(b, TimeSpan.Zero, color))
                .ToList();

            timelines.Add(new RoomTimeline
            {
                RoomName = room.RoomName,
                RoomColor = color,
                Bookings = timelineItems
            });
        }

        RoomTimelines = new ObservableCollection<RoomTimeline>(timelines);
    }
}
