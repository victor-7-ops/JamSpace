using JamSpace.Shared.Models;
using JamSpace.Shared.DTOs;
using System.Net.Http.Json;

namespace JamSpace.Web.Services;

public class JamSpaceWebApiClient
{
    private readonly HttpClient _httpClient;

    public JamSpaceWebApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Room>?> GetRoomsAsync()
    {
        try 
        {
            return await _httpClient.GetFromJsonAsync<List<Room>>("rooms");
        }
        catch { return new List<Room>(); }
    }

    public async Task<List<Equipment>?> GetEquipmentAsync()
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<List<Equipment>>("equipment");
        }
        catch { return new List<Equipment>(); }
    }

    public async Task<BookingResponseDto?> CreateBookingAsync(BookingRequestDto request)
    {
        var response = await _httpClient.PostAsJsonAsync("bookings", request);
        var content = await response.Content.ReadAsStringAsync();
        
        try 
        {
            return System.Text.Json.JsonSerializer.Deserialize<BookingResponseDto>(content, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch 
        {
            return new BookingResponseDto 
            { 
                IsSuccess = false, 
                Message = $"API Connection Error ({response.StatusCode}). Please ensure the Backend API is running." 
            };
        }
    }
}
