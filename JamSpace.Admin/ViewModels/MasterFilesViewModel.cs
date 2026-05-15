using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JamSpace.Admin.Services;
using JamSpace.Shared.Models;
using MaterialDesignThemes.Wpf;

namespace JamSpace.Admin.ViewModels;

public partial class MasterFilesViewModel : ObservableObject
{
    private readonly JamSpaceApiClient _apiClient;
    private readonly ISnackbarMessageQueue _snackbar;

    [ObservableProperty]
    private ObservableCollection<Room> _rooms = new();

    [ObservableProperty]
    private ObservableCollection<Equipment> _equipment = new();

    [ObservableProperty]
    private Room _editingRoom = new();

    [ObservableProperty]
    private Equipment _editingEquipment = new();

    public MasterFilesViewModel(JamSpaceApiClient apiClient, ISnackbarMessageQueue snackbar)
    {
        _apiClient = apiClient;
        _snackbar = snackbar;
        _ = LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        var rooms = await _apiClient.GetRoomsAsync();
        if (rooms != null) Rooms = new ObservableCollection<Room>(rooms);

        var equipment = await _apiClient.GetEquipmentAsync();
        if (equipment != null) Equipment = new ObservableCollection<Equipment>(equipment);
    }

    // --- Rooms Commands ---
    [RelayCommand]
    private void SelectRoom(Room room)
    {
        if (room == null) return;
        EditingRoom = new Room 
        { 
            RoomId = room.RoomId, 
            RoomName = room.RoomName, 
            HourlyRate = room.HourlyRate, 
            Capacity = room.Capacity,
            MaintenanceStatus = room.MaintenanceStatus 
        };
    }

    [RelayCommand]
    private void ClearRoomForm()
    {
        EditingRoom = new Room();
    }

    [RelayCommand]
    private async Task SaveRoomAsync()
    {
        try 
        {
            if (string.IsNullOrWhiteSpace(EditingRoom.RoomName))
            {
                _snackbar.Enqueue("Room Name is required.");
                return;
            }

            // Create a clean object without navigation properties
            var roomToSave = new Room 
            { 
                RoomId = EditingRoom.RoomId, 
                RoomName = EditingRoom.RoomName, 
                HourlyRate = EditingRoom.HourlyRate,
                Capacity = EditingRoom.Capacity,
                MaintenanceStatus = EditingRoom.MaintenanceStatus
            };

            bool success;
            if (roomToSave.RoomId == 0)
            {
                success = await _apiClient.CreateRoomAsync(roomToSave);
            }
            else
            {
                success = await _apiClient.UpdateRoomAsync(roomToSave);
            }

            if (success)
            {
                _snackbar.Enqueue("Room saved successfully.");
                await LoadDataAsync();
                ClearRoomForm();
            }
            else
            {
                _snackbar.Enqueue("Failed to save room. Check API connection.");
            }
        }
        catch (Exception ex)
        {
            _snackbar.Enqueue($"Critical Error: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task DeleteRoomAsync(int id)
    {
        try 
        {
            if (await _apiClient.DeleteRoomAsync(id))
            {
                _snackbar.Enqueue("Room deleted.");
                await LoadDataAsync();
            }
            else
            {
                _snackbar.Enqueue("Failed to delete room.");
            }
        }
        catch (Exception ex)
        {
            _snackbar.Enqueue($"Error: {ex.Message}");
        }
    }

    // --- Equipment Commands ---
    [RelayCommand]
    private void SelectEquipment(Equipment eq)
    {
        if (eq == null) return;
        EditingEquipment = new Equipment 
        { 
            EquipmentId = eq.EquipmentId, 
            EquipmentName = eq.EquipmentName, 
            HourlyRate = eq.HourlyRate, 
            TotalQuantity = eq.TotalQuantity 
        };
    }

    [RelayCommand]
    private void ClearEquipmentForm()
    {
        EditingEquipment = new Equipment();
    }

    [RelayCommand]
    private async Task SaveEquipmentAsync()
    {
        try 
        {
            if (string.IsNullOrWhiteSpace(EditingEquipment.EquipmentName))
            {
                _snackbar.Enqueue("Equipment Name is required.");
                return;
            }

            var eqToSave = new Equipment 
            { 
                EquipmentId = EditingEquipment.EquipmentId, 
                EquipmentName = EditingEquipment.EquipmentName, 
                HourlyRate = EditingEquipment.HourlyRate, 
                TotalQuantity = EditingEquipment.TotalQuantity 
            };

            bool success;
            if (eqToSave.EquipmentId == 0)
            {
                success = await _apiClient.CreateEquipmentAsync(eqToSave);
            }
            else
            {
                success = await _apiClient.UpdateEquipmentAsync(eqToSave);
            }

            if (success)
            {
                _snackbar.Enqueue("Equipment saved successfully.");
                await LoadDataAsync();
                ClearEquipmentForm();
            }
            else
            {
                _snackbar.Enqueue("Failed to save equipment.");
            }
        }
        catch (Exception ex)
        {
            _snackbar.Enqueue($"Critical Error: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task DeleteEquipmentAsync(int id)
    {
        if (await _apiClient.DeleteEquipmentAsync(id))
        {
            _snackbar.Enqueue("Equipment deleted.");
            await LoadDataAsync();
        }
        else
        {
            _snackbar.Enqueue("Failed to delete equipment.");
        }
    }
}
