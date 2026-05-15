using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JamSpace.Shared.Models;

public class Room
{
    [Key]
    public int RoomId { get; set; }

    [Required]
    [MaxLength(100)]
    public string RoomName { get; set; } = string.Empty;

    public int Capacity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal HourlyRate { get; set; }

    public MaintenanceStatusEnum MaintenanceStatus { get; set; }

    // Navigation properties
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
