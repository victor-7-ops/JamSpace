using JamSpace.Shared.Models;
using System.ComponentModel.DataAnnotations;

namespace JamSpace.Web.Models;

public class BookingViewModel
{
    public List<Room> AvailableRooms { get; set; } = new();
    public List<Equipment> AvailableEquipment { get; set; } = new();

    [Required]
    public int SelectedRoomId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime BookingDate { get; set; } = DateTime.Today;

    [Required]
    public TimeSpan StartTime { get; set; } = new TimeSpan(10, 0, 0);

    [Required]
    public TimeSpan EndTime { get; set; } = new TimeSpan(12, 0, 0);

    public List<EquipmentSelectionViewModel> EquipmentSelections { get; set; } = new();
}

public class EquipmentSelectionViewModel
{
    public int EquipmentId { get; set; }
    public string Name { get; set; } = "";
    public decimal HourlyRate { get; set; }
    public int Quantity { get; set; }
}
