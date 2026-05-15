using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JamSpace.Shared.Models;

public class Booking
{
    [Key]
    public int BookingId { get; set; }

    public int BandId { get; set; }
    
    public int RoomId { get; set; }
    
    public int BookedByUserId { get; set; }

    [Required]
    public DateTime BookingDate { get; set; }

    [Required]
    public TimeSpan StartTime { get; set; }

    [Required]
    public TimeSpan EndTime { get; set; }

    public BookingSourceEnum BookingSource { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal RoomRateSnapshot { get; set; }

    public BookingStatusEnum Status { get; set; }

    public PaymentStatusEnum PaymentStatus { get; set; }

    // Computed Fields
    [NotMapped]
    public double DurationHours => (EndTime - StartTime).TotalHours;

    [NotMapped]
    public decimal RoomSubtotal => RoomRateSnapshot * (decimal)DurationHours;

    // Navigation properties
    public Band Band { get; set; } = null!;
    public Room Room { get; set; } = null!;
    public User BookedByUser { get; set; } = null!;
    public ICollection<BookingEquipment> BookingEquipments { get; set; } = new List<BookingEquipment>();
}
