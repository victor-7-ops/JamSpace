using System.Net.Http;
using System.Net.Http.Json;
using JamSpace.Shared.Models;
using JamSpace.Shared.DTOs;

namespace JamSpace.Admin.Services;

public class JamSpaceApiClient
{
    private readonly HttpClient _httpClient;

    public JamSpaceApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Room>?> GetRoomsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Room>>("rooms");
    }

    public async Task<List<Equipment>?> GetEquipmentAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Equipment>>("equipment");
    }

    public async Task<BookingResponseDto?> CreateBookingAsync(BookingRequestDto request)
    {
        var response = await _httpClient.PostAsJsonAsync("bookings", request);
        
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<BookingResponseDto>();
        }
        else
        {
            try 
            {
                var errorResponse = await response.Content.ReadFromJsonAsync<BookingResponseDto>();
                return errorResponse;
            }
            catch
            {
                return new BookingResponseDto { IsSuccess = false, Message = "An unknown error occurred." };
            }
        }
    }

    public async Task<bool> CreateRoomAsync(Room room)
    {
        var response = await _httpClient.PostAsJsonAsync("rooms", room);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateRoomAsync(Room room)
    {
        var response = await _httpClient.PutAsJsonAsync($"rooms/{room.RoomId}", room);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteRoomAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"rooms/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> CreateEquipmentAsync(Equipment equipment)
    {
        var response = await _httpClient.PostAsJsonAsync("equipment", equipment);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateEquipmentAsync(Equipment equipment)
    {
        var response = await _httpClient.PutAsJsonAsync($"equipment/{equipment.EquipmentId}", equipment);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteEquipmentAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"equipment/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<List<BookingSummaryDto>?> GetDailyBookingsAsync(DateTime date)
    {
        return await _httpClient.GetFromJsonAsync<List<BookingSummaryDto>>($"bookings?date={date:yyyy-MM-dd}");
    }
}
