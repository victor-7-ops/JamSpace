using Microsoft.AspNetCore.Mvc;
using JamSpace.Web.Services;
using JamSpace.Web.Models;
using JamSpace.Shared.DTOs;

namespace JamSpace.Web.Controllers;

public class BookingController : Controller
{
    private readonly JamSpaceWebApiClient _apiClient;

    public BookingController(JamSpaceWebApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index()
    {
        var rooms = await _apiClient.GetRoomsAsync();
        var equipment = await _apiClient.GetEquipmentAsync();

        var model = new BookingViewModel
        {
            AvailableRooms = rooms ?? new(),
            AvailableEquipment = equipment ?? new(),
            EquipmentSelections = equipment?.Select(e => new EquipmentSelectionViewModel 
            { 
                EquipmentId = e.EquipmentId, 
                Name = e.EquipmentName,
                HourlyRate = e.HourlyRate
            }).ToList() ?? new()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingViewModel model)
    {
        // Basic validation check
        if (model.EndTime <= model.StartTime)
        {
            ModelState.AddModelError("", "End time must be after start time.");
        }

        if (!ModelState.IsValid)
        {
            model.AvailableRooms = await _apiClient.GetRoomsAsync() ?? new();
            model.AvailableEquipment = await _apiClient.GetEquipmentAsync() ?? new();
            return View("Index", model);
        }

        // Hardcode User and Band for now
        var request = new BookingRequestDto
        {
            RoomId = model.SelectedRoomId,
            BookedByUserId = 1,
            BandId = 1,
            Date = model.BookingDate,
            StartTime = model.StartTime,
            EndTime = model.EndTime,
            Equipment = model.EquipmentSelections
                .Where(s => s.Quantity > 0)
                .Select(s => new EquipmentRequestDto { EquipmentId = s.EquipmentId, Quantity = s.Quantity })
                .ToList()
        };

        var response = await _apiClient.CreateBookingAsync(request);

        if (response != null && response.IsSuccess)
        {
            TempData["SuccessMessage"] = "Booking confirmed! We'll see you then.";
            return RedirectToAction("Index");
        }
        else
        {
            ViewBag.ErrorMessage = response?.Message ?? "A conflict occurred. Please try a different time.";
            
            // Reload lists
            model.AvailableRooms = await _apiClient.GetRoomsAsync() ?? new();
            model.AvailableEquipment = await _apiClient.GetEquipmentAsync() ?? new();
            return View("Index", model);
        }
    }
}
