using System.ComponentModel.DataAnnotations;
using JamSpace.Shared.Models;

namespace JamSpace.Shared.DTOs;

public class BookingRequestDto
{
    public int RoomId { get; set; }
    
    public int BandId { get; set; }
    
    public int BookedByUserId { get; set; }

    [Required]
    public DateTime Date { get; set; }

    [Required]
    public TimeSpan StartTime { get; set; }

    [Required]
    public TimeSpan EndTime { get; set; }

    public BookingSourceEnum BookingSource { get; set; }

    public List<EquipmentRequestDto> Equipment { get; set; } = new();
}
