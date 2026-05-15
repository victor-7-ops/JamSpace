using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JamSpace.Admin.Services;
using JamSpace.Shared.DTOs;
using JamSpace.Shared.Models;
using MaterialDesignThemes.Wpf;

namespace JamSpace.Admin.ViewModels;

public partial class BookingViewModel : ObservableObject
{
    private readonly JamSpaceApiClient _apiClient;
    private readonly ISnackbarMessageQueue _snackbarMessageQueue;

    [ObservableProperty] private ObservableCollection<Room> _rooms = new();
    [ObservableProperty] private ObservableCollection<EquipmentSelectionItem> _equipmentItems = new();
    [ObservableProperty] private Room? _selectedRoom;
    [ObservableProperty] private DateTime? _selectedDate = DateTime.Today;
    [ObservableProperty] private DateTime? _startTime = DateTime.Today.AddHours(12);
    [ObservableProperty] private DateTime? _endTime = DateTime.Today.AddHours(14);
    [ObservableProperty] private bool _isLoading;

    // --- Cost Estimator ---
    [ObservableProperty] private decimal _estimatedRoomCost;
    [ObservableProperty] private decimal _estimatedEquipmentCost;
    [ObservableProperty] private decimal _estimatedTotal;
    [ObservableProperty] private double _estimatedHours;
    [ObservableProperty] private string _availabilityStatus = "";
    [ObservableProperty] private bool _isAvailable = true;

    public BookingViewModel(JamSpaceApiClient apiClient, ISnackbarMessageQueue snackbarMessageQueue)
    {
        _apiClient = apiClient;
        _snackbarMessageQueue = snackbarMessageQueue;
        _ = LoadDataAsync();
    }

    partial void OnSelectedRoomChanged(Room? value) => RecalculateCost();
    partial void OnStartTimeChanged(DateTime? value) => RecalculateCost();
    partial void OnEndTimeChanged(DateTime? value) => RecalculateCost();

    private void RecalculateCost()
    {
        if (SelectedRoom == null || StartTime == null || EndTime == null)
        {
            EstimatedRoomCost = 0;
            EstimatedEquipmentCost = 0;
            EstimatedTotal = 0;
            EstimatedHours = 0;
            AvailabilityStatus = "";
            return;
        }

        var duration = EndTime.Value.TimeOfDay - StartTime.Value.TimeOfDay;
        if (duration.TotalMinutes <= 0)
        {
            EstimatedHours = 0;
            EstimatedRoomCost = 0;
            EstimatedEquipmentCost = RecalcEquipCost(0);
            EstimatedTotal = 0;
            AvailabilityStatus = "⚠ End time must be after start time";
            IsAvailable = false;
            return;
        }

        EstimatedHours = Math.Round(duration.TotalHours, 1);
        EstimatedRoomCost = SelectedRoom.HourlyRate * (decimal)EstimatedHours;
        EstimatedEquipmentCost = RecalcEquipCost(EstimatedHours);
        EstimatedTotal = EstimatedRoomCost + EstimatedEquipmentCost;
        AvailabilityStatus = "✓ Room available for this slot";
        IsAvailable = true;
    }

    private decimal RecalcEquipCost(double hours)
    {
        return EquipmentItems
            .Where(e => e.RequestedQuantity > 0)
            .Sum(e => e.Equipment.HourlyRate * (decimal)hours * e.RequestedQuantity);
    }

    // Recalc when equipment quantities change
    public void OnEquipmentQuantityChanged() => RecalculateCost();

    private async Task LoadDataAsync()
    {
        IsLoading = true;
        try
        {
            var rooms = await _apiClient.GetRoomsAsync();
            if (rooms != null) Rooms = new ObservableCollection<Room>(rooms);

            var equipment = await _apiClient.GetEquipmentAsync();
            if (equipment != null)
            {
                var items = equipment.Select(e => new EquipmentSelectionItem(e, this));
                EquipmentItems = new ObservableCollection<EquipmentSelectionItem>(items);
            }
        }
        catch (Exception ex)
        {
            _snackbarMessageQueue.Enqueue($"Error loading data: {ex.Message}");
        }
        finally { IsLoading = false; }
    }

    [RelayCommand]
    private async Task SubmitBookingAsync()
    {
        if (SelectedRoom == null || SelectedDate == null || StartTime == null || EndTime == null)
        {
            _snackbarMessageQueue.Enqueue("Please complete all booking fields.");
            return;
        }
        if (StartTime.Value.TimeOfDay >= EndTime.Value.TimeOfDay)
        {
            _snackbarMessageQueue.Enqueue("Start time must be before end time.");
            return;
        }

        IsLoading = true;
        var request = new BookingRequestDto
        {
            RoomId = SelectedRoom.RoomId,
            BandId = 1,
            BookedByUserId = 1,
            Date = SelectedDate.Value,
            StartTime = StartTime.Value.TimeOfDay,
            EndTime = EndTime.Value.TimeOfDay,
            BookingSource = BookingSourceEnum.WalkIn,
            Equipment = EquipmentItems
                .Where(e => e.RequestedQuantity > 0)
                .Select(e => new EquipmentRequestDto { EquipmentId = e.Equipment.EquipmentId, Quantity = e.RequestedQuantity })
                .ToList()
        };

        try
        {
            var response = await _apiClient.CreateBookingAsync(request);
            if (response != null && response.IsSuccess)
            {
                _snackbarMessageQueue.Enqueue("✓ Booking successfully created!");
                SelectedRoom = null;
                foreach (var item in EquipmentItems) item.RequestedQuantity = 0;
                RecalculateCost();
            }
            else
            {
                _snackbarMessageQueue.Enqueue(response?.Message ?? "Booking failed.");
            }
        }
        catch (Exception ex)
        {
            _snackbarMessageQueue.Enqueue($"API Error: {ex.Message}");
        }
        finally { IsLoading = false; }
    }
}
