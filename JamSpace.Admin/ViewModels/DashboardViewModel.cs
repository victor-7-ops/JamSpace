using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JamSpace.Admin.Services;
using JamSpace.Shared.DTOs;

namespace JamSpace.Admin.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private readonly JamSpaceApiClient _apiClient;

    // --- KPI Cards ---
    [ObservableProperty] private int _totalBookingsToday;
    [ObservableProperty] private int _activeRoomsCount;
    [ObservableProperty] private int _availableRoomsCount;
    [ObservableProperty] private decimal _revenueToday;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private string _currentDate = DateTime.Now.ToString("dddd, MMMM dd yyyy");

    // --- Recent Bookings List ---
    [ObservableProperty]
    private ObservableCollection<RecentBookingItem> _recentBookings = new();

    // --- Upcoming Bookings (next sessions) ---
    [ObservableProperty]
    private ObservableCollection<RecentBookingItem> _upcomingBookings = new();

    public DashboardViewModel(JamSpaceApiClient apiClient)
    {
        _apiClient = apiClient;
        _ = LoadDashboardAsync();
    }

    [RelayCommand]
    public async Task RefreshAsync()
    {
        await LoadDashboardAsync();
    }

    private async Task LoadDashboardAsync()
    {
        IsLoading = true;
        try
        {
            var now = TimeSpan.FromTicks(DateTime.Now.TimeOfDay.Ticks);

            // Fetch today's bookings + all rooms
            var todaysBookings = await _apiClient.GetDailyBookingsAsync(DateTime.Today);
            var rooms = await _apiClient.GetRoomsAsync();

            int totalRooms = rooms?.Count ?? 0;

            if (todaysBookings != null)
            {
                TotalBookingsToday = todaysBookings.Count;

                // Active = currently happening
                ActiveRoomsCount = todaysBookings
                    .Count(b => b.StartTime <= now && b.EndTime >= now);

                // Revenue = sum of (duration hours × room hourly rate) – estimate
                // We use a flat ₱300/hr per booking as an estimate if rooms data is not linked
                RevenueToday = todaysBookings
                    .Sum(b => (decimal)(b.EndTime - b.StartTime).TotalHours * 300m);

                // Available = rooms that have no active booking right now
                var bookedRoomIds = todaysBookings
                    .Where(b => b.StartTime <= now && b.EndTime >= now)
                    .Select(b => b.RoomId)
                    .ToHashSet();
                AvailableRoomsCount = totalRooms - bookedRoomIds.Count;

                // Recent Bookings — last 5 by booking time (latest end times first)
                var recent = todaysBookings
                    .OrderByDescending(b => b.StartTime)
                    .Take(5)
                    .Select(b => new RecentBookingItem(b, now))
                    .ToList();
                RecentBookings = new ObservableCollection<RecentBookingItem>(recent);

                // Upcoming — next sessions that haven't started yet
                var upcoming = todaysBookings
                    .Where(b => b.StartTime > now)
                    .OrderBy(b => b.StartTime)
                    .Take(3)
                    .Select(b => new RecentBookingItem(b, now))
                    .ToList();
                UpcomingBookings = new ObservableCollection<RecentBookingItem>(upcoming);
            }
            else
            {
                TotalBookingsToday = 0;
                ActiveRoomsCount = 0;
                AvailableRoomsCount = totalRooms;
                RevenueToday = 0;
                RecentBookings.Clear();
                UpcomingBookings.Clear();
            }
        }
        catch
        {
            // API might be offline; show empty state gracefully
            TotalBookingsToday = 0;
            ActiveRoomsCount = 0;
            RevenueToday = 0;
        }
        finally
        {
            IsLoading = false;
        }
    }
}

/// <summary>Helper class to display a booking row with a computed status label &amp; color.</summary>
public class RecentBookingItem
{
    public BookingSummaryDto Booking { get; }
    public string TimeRange { get; }
    public string StatusLabel { get; }
    public string StatusColor { get; }
    public string BandName => Booking.BandName;
    public string RoomName => Booking.RoomName;

    public RecentBookingItem(BookingSummaryDto booking, TimeSpan now)
    {
        Booking = booking;

        // Format times as 12-hour
        var start = DateTime.Today.Add(booking.StartTime).ToString("h:mm tt");
        var end   = DateTime.Today.Add(booking.EndTime).ToString("h:mm tt");
        TimeRange = $"{start} – {end}";

        if (now >= booking.StartTime && now <= booking.EndTime)
        {
            StatusLabel = "● LIVE";
            StatusColor = "#4CAF50"; // Green
        }
        else if (booking.StartTime > now)
        {
            StatusLabel = "▶ UPCOMING";
            StatusColor = "#2196F3"; // Blue
        }
        else
        {
            StatusLabel = "✓ DONE";
            StatusColor = "#9E9E9E"; // Grey
        }
    }
}
